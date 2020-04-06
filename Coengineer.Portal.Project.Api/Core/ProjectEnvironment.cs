using System;
using System.Reflection;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Project.Api
{
    public class ProjectEnvironment : EnvironmentSettingsBase, IProjectEnvironment
    {
        public void LogSettings()
        {
            Console.WriteLine("Environment Settings\n");
            Console.WriteLine("==================================================");

            PropertyInfo[] properties = typeof(ProjectEnvironment).GetProperties();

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
    }
}
