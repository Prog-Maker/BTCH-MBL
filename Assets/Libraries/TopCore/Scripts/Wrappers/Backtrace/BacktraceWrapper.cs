using UnityEngine;
#if USE_BACKTRACE
using Backtrace.Unity;
using Backtrace.Unity.Model;
#endif

namespace TopCore
{
    /// <summary>
    ///     BacktraceWrapper v.1.0.1 | 01.01.2023
    ///     Оьбертка над Backtrace
    /// </summary>
    /// History
    /// v.1.0.1 [01.02.2024] - добавил дефайн USE_BACKTRACE
    public class BacktraceWrapper : MonoBehaviour
    {
#if USE_BACKTRACE
        private static BacktraceClient _backtraceClient;

        private void Awake()
        {
            _backtraceClient = GetComponent<BacktraceClient>();
        }

        public static void SendReport(string message,  Dictionary<string, string> attributes)
        {
            var report = new BacktraceReport(
                exception: new Exception(message),
                attributes: attributes
            );
            _backtraceClient.Send(report);
        }

        public static void SendReport(Exception exception,  Dictionary<string, string> attributes)
        {
            var report = new BacktraceReport(
                exception: exception,
                attributes: attributes
            );
            _backtraceClient.Send(report);
        }
#endif
    }
}