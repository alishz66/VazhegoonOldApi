using LoggerService.Interfaces;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Text;

namespace LoggerService.Infra
{
    public class LoggerManager : ILoggerManager
    {
        private static ILogger logger = LogManager.GetCurrentClassLogger();

        public LoggerManager()
        {
        }

        public void LogDebug(string message)
        {
            logger.Debug(message);
        }

        public void LogError(string message)
        {
            logger.Error(message);
        }

        public void LogInfo(string message)
        {
            logger.Info(message);
        }

        public void LogWarn(string message)
        {
            logger.Warn(message);
        }
        public void LogApiExecutation(string entityName, string message, object serializedModel = null)
        {
            if (!logger.IsInfoEnabled) return;
            if (typeof(object).IsClass)
                Write(LogLevel.Info, "ApiExecutation", message, entityName, JsonConvert.SerializeObject(serializedModel));
            else
                Write(LogLevel.Info, "ApiExecutation", message, entityName, serializedModel.ToString());
            //logger.Log(LogLevel.Info, "","");
        }

        public void LogGameHub(string methodName, string message, object serializedModel = null)
        {
            if (!logger.IsInfoEnabled) return;
            if (typeof(object).IsClass)
                Write(LogLevel.Info, "GameHub", message, methodName, JsonConvert.SerializeObject(serializedModel));
            else
                Write(LogLevel.Info, "GameHub", message, methodName, serializedModel.ToString());
            //logger.Log(LogLevel.Info, "","");
        }

        public void LogBot(string methodName, string message, object serializedModel = null)
        {
            if (!logger.IsInfoEnabled) return;
            if (typeof(object).IsClass)
                Write(LogLevel.Info, "BOT", message, methodName, JsonConvert.SerializeObject(serializedModel));
            else
                Write(LogLevel.Info, "BOT", message, methodName, serializedModel.ToString());
            //logger.Log(LogLevel.Info, "","");
        }

        private void Write(LogLevel level, string customLevel, string message, string entityName, string serializedModel = null)
        {
            LogEventInfo le = new LogEventInfo(level, logger.Name, message);
            //le.Context["CustomLogLevel"] = customLevel;
            le.Properties.Add("CustomLogLevel", customLevel);
            le.Properties.Add("EntityName", entityName);
            if (serializedModel != null)
            {
                le.Properties.Add("SerializedModel", serializedModel);
            }
            logger.Log(typeof(LoggerManager), le);
        }

        public void LogBusinessError(string entityName, string message, object serializedModel = null)
        {
            if (!logger.IsInfoEnabled) return;
            if (typeof(object).IsClass)
                Write(LogLevel.Error, "BLErrors", message, entityName, JsonConvert.SerializeObject(serializedModel));
            else
                Write(LogLevel.Info, "BLErrors", message, entityName, serializedModel.ToString());
        }
    }
}
