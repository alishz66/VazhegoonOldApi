using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.DAL.Infra
{
    public static class Connection
    {
        private static string _mainConnection;
        public static void SetConnectionString(string mainConnection)
        {
            _mainConnection = mainConnection;
        }
        public static string GetMainConnectionString()
        {
            return _mainConnection;
        }
    }
}
