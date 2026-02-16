using System;
using System.Collections.Generic;
using System.Text;

namespace LoggerService.Interfaces
{
    public interface ILoggerManager
    {
        void LogInfo(string message);
        void LogWarn(string message);
        void LogDebug(string message);
        void LogError(string message);
        void LogApiExecutation(string entityName, string message, object serializedModel = null);
        void LogBusinessError(string entityName, string message, object serializedModel = null);
        void LogGameHub(string methodName,string message, object serializedModel = null);
        void LogBot(string methodName, string message, object serializedModel = null);
    }
}
