using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Timesheet.Api
{
    public class EnvironmentSettings : IEnvironmentSettings
    {
        public string DbHost => this._GetEnvVariable(EnvironmentConstants.DbHost);

        public string DbPort => this._GetEnvVariable(EnvironmentConstants.DbPort);

        public string DbName => this._GetEnvVariable(EnvironmentConstants.DbName);

        public string DbUser => this._GetEnvVariable(EnvironmentConstants.DbUser);

        public string DbPassword => this._GetEnvVariable(EnvironmentConstants.DbPassword);

        public string DbPooling => this._GetEnvVariable(EnvironmentConstants.DbPooling);


        public void LogSettings()
        {
            Console.WriteLine("Environment Settings\n");
            Console.WriteLine("==================================================");

            PropertyInfo[] properties = typeof(EnvironmentSettings).GetProperties();

            foreach (PropertyInfo property in properties)
            {
                var name = property.Name;
                if (name != "Item")
                {
                    var value = property.GetValue(this);
                    Console.WriteLine($"{name}: {value}\n");
                }
            }

            Console.WriteLine("==================================================\n");
        }

        private string _GetEnvVariable(string environmentKey)
        {
            try
            {
                return Environment.GetEnvironmentVariable(environmentKey);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
