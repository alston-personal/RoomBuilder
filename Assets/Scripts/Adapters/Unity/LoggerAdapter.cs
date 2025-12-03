using UnityEngine;
// 明確引用 Core，避免 ILogger 衝突
using ICoreLogger = MyGame.Core.ILogger; 

namespace MyGame.Adapters.Unity
{
    public class LoggerAdapter : ICoreLogger
    {
        private const string Prefix = "[Core] ";

        public void Log(string message) => Debug.Log($"{Prefix}{message}");
        public void LogWarning(string message) => Debug.LogWarning($"{Prefix}{message}");
        public void LogError(string message) => Debug.LogError($"{Prefix}{message}");
    }
}