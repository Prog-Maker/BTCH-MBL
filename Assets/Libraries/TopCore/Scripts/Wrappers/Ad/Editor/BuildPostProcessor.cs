// filename BuildPostProcessor.cs
// put it in a folder Assets/Editor/

#if UNITY_IOS
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

public class BuildPostProcessor
{
	[PostProcessBuild]
	public static void ChangeXcodePlist(BuildTarget buildTarget, string path)
	{
		if (buildTarget == BuildTarget.iOS)
		{
			string plistPath = path + "/Info.plist";
			PlistDocument plist = new PlistDocument();
			plist.ReadFromFile(plistPath);

			PlistElementDict rootDict = plist.root;

			Debug.Log(">> Automation, plist ... <<");

			// rootDict.SetString("GADApplicationIdentifier", "ca-app-pub-5572644294330645~4201423137");
			rootDict.SetString("NSLocationWhenInUseUsageDescription", "Requires for the actual ADS for you.");
			rootDict.SetString("NSCalendarsUsageDescription", "Requires to add some events for you.");

			// IronSource identifier.
			// rootDict.SetString("SKAdNetworkIdentifier", "SU67R6K2V3.skadnetwork");

			// Network items.
			//PlistElementArray array = rootDict.CreateArray("SKAdNetworkItems");
			//array.AddString("v9wttpbfk9.skadnetwork"); // Facebook.
			//array.AddString("n38lu8286q.skadnetwork"); // Facebook.

			// array.AddString("4PFYVQ9L8R.skadnetwork"); // AdColony
			// array.AddString("cstr6suwn9.skadnetwork"); // AdMob
			// array.AddString("ludvb6z3bs.skadnetwork"); // AppLovin
			// array.AddString("F38H382JLK.skadnetwork"); // Chartboost
			// array.AddString("V4NXQHLYQP.skadnetwork"); // Maio
			// array.AddString("22mmun2rn5.skadnetwork"); // Pangle (Non CN)
			// array.AddString("238da6jt44.skadnetwork"); // Pangle (CN)
			// array.AddString("4DZT52R2T5.skadnetwork"); // Unity Ads
			// array.AddString("GTA9LK7P23.skadnetwork"); // Vungle

			// example of changing a value:
			// rootDict.SetString("CFBundleVersion", "6.6.6");

			// example of adding a boolean key...
			// < key > ITSAppUsesNonExemptEncryption </ key > < false />
			rootDict.SetBoolean("ITSAppUsesNonExemptEncryption", false);

			File.WriteAllText(plistPath, plist.WriteToString());
		}
	}

	[PostProcessBuildAttribute(1)]
	public static void OnPostProcessBuild(BuildTarget target, string path)
	{
		if (target == BuildTarget.iOS) {

			PBXProject project = new PBXProject();
			string sPath = PBXProject.GetPBXProjectPath(path);
			project.ReadFromFile(sPath);

#if UNITY_2019_3_OR_NEWER
      		var targetGuid = project.GetUnityFrameworkTargetGuid();
#else
      		var targetGuid = project.TargetGuidByName(PBXProject.GetUnityTargetName());
#endif
			string g = project.TargetGuidByName(targetGuid);

			// todo: Uncomment this if required frameworks settings setup.
			// ModifyFrameworksSettings(project, g);

			// modify frameworks and settings as desired
			File.WriteAllText(sPath, project.WriteToString());
		}
	}

	private static void ModifyFrameworksSettings(PBXProject project, string g)
	{
		// add hella frameworks

		Debug.Log(">> Automation, Frameworks... <<");

		project.AddFrameworkToProject(g, "blah.framework", false);
		project.AddFrameworkToProject(g, "libz.tbd", false);

		// go insane with build settings

		Debug.Log(">> Automation, Settings... <<");

		project.AddBuildProperty(g,
			"LIBRARY_SEARCH_PATHS",
			"../blahblah/lib");

		project.AddBuildProperty(g,
			"OTHER_LDFLAGS",
			"-lsblah -lbz2");

		// note that, due to some Apple shoddyness, you usually need to turn this off
		// to allow the project to ARCHIVE correctly (ie, when sending to testflight):
		project.AddBuildProperty(g,
			"ENABLE_BITCODE",
			"false");
	}

}
#endif