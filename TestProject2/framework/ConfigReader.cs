using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject2.framework
{
    public static class ConfigReader
    {
        private static readonly IConfiguration _config;

        static ConfigReader()
        {
            _config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public static string Environment => _config["Environment"];
        public static string User => _config["User"];
        public static string Password => _config["Password"];
        public static string sessionid => _config["sessionid"];
        public static string eventId => _config["eventId"];
    }
}
