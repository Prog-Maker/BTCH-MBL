using System;
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Diagnostics;
using System.Text;

namespace TopCore
{
    public class AndroidSymbolShrinker
    {
        private static string _lastSymbolToShrinkLocation = nameof(_lastSymbolToShrinkLocation);

        private class ProcessResult
        {
            private int exitCode { get; }
            private string stdOut { get; }
            private string stdErr { get; }

            internal bool failure => exitCode != 0;
            internal ProcessResult(int exitCode, string stdOut, string stdErr)
            {
                this.exitCode = exitCode;
                this.stdOut = stdOut;
                this.stdErr = stdErr;
            }

            public override string ToString()
            {
                return $"Exit Code: {exitCode}\nStdOut:\n{stdOut}\nStdErr:\n{stdErr}";
            }
        }

        private static void Log(string message)
        {
            UnityEngine.Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, message);
        }

        private static ProcessResult RunProcess(string workingDirectory, string fileName, string args)
        {
            Log($"Executing {fileName} {args} (Working Directory: {workingDirectory}");
            var process = new Process();
            process.StartInfo.FileName = fileName;
            process.StartInfo.Arguments = args;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.WorkingDirectory = workingDirectory;
            process.StartInfo.CreateNoWindow = true;
            var output = new StringBuilder();
            process.OutputDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    output.AppendLine(e.Data);
                }
            };

            var error = new StringBuilder();
            process.ErrorDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    error.AppendLine(e.Data);
                }
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();

            Log($"{fileName} exited with {process.ExitCode}");
            return new ProcessResult(process.ExitCode, output.ToString(), error.ToString());
        }

        private static void Cleanup(string path)
        {
            if (Directory.Exists(path))
            {
                Log($"Delete {path}");
                Directory.Delete(path, true);
            }
            if (File.Exists(path))
            {
                Log($"Delete {path}");
                File.Delete(path);
            }
        }

        [MenuItem("Tools/Utils/Shrink Android Symbols")]
        public static void ShrinkSymbols()
        {
            string location = EditorPrefs.GetString(_lastSymbolToShrinkLocation, Path.Combine(Application.dataPath, ".."));
            location = EditorUtility.OpenFilePanel(
                "Open Android Symbol Package to shrink",
                location, "*.zip");

            if (string.IsNullOrEmpty(location))
            {
                return;
            }

            string targetDirectory = Path.GetDirectoryName(location);
            if (targetDirectory == null)
            {
                throw new NullReferenceException($"Directore {location} not found.");
            }

            string intermediatePath = Path.Combine(targetDirectory, "TempShrink");
            string newZip = Path.Combine(targetDirectory, Path.GetFileNameWithoutExtension(location) + ".small.zip");
            EditorPrefs.SetString(_lastSymbolToShrinkLocation, targetDirectory);

            string zipFileName = Path.GetFullPath(Path.Combine(EditorApplication.applicationContentsPath, "Tools", "7z"));
            if (Application.platform == RuntimePlatform.WindowsEditor)
            {
                zipFileName += ".exe";
            }

            if (!File.Exists(zipFileName))
            {
                throw new Exception($"Failed to locate {zipFileName}");
            }

            Cleanup(intermediatePath);
            Cleanup(newZip);
            var result = RunProcess(targetDirectory, zipFileName, $"x -o\"{intermediatePath}\" \"{location}\"");
            if (result.failure)
            {
                throw new Exception(result.ToString());
            }

            EditorUtility.DisplayProgressBar("Shrinking symbols", "Deleting/Renaming/Compressing symbol files", 0.5f);
            string[] files = Directory.GetFiles(intermediatePath, "*.*", SearchOption.AllDirectories);
            const string symSo = ".sym.so";
            foreach (string file in files)
            {
                if (file.EndsWith(".dbg.so"))
                {
                    Cleanup(file);
                }

                if (!file.EndsWith(symSo))
                {
                    continue;
                }

                string fileSo = file[..^symSo.Length] + ".so";
                Log($"Rename {file} --> {fileSo}");
                File.Move(file, fileSo);
            }

            result = RunProcess(intermediatePath, zipFileName, $"a -tzip \"{newZip}\"");
            EditorUtility.ClearProgressBar();
            if (result.failure)
            {
                throw new Exception(result.ToString());
            }

            Cleanup(intermediatePath);

            Log($"New small symbol package: {newZip}");
            EditorUtility.RevealInFinder(newZip);
        }
    }
}