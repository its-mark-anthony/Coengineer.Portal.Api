using System.Collections.Generic;

namespace Coengineer.Portal.Shared
{
    public class SettingValueUtility
    {
        private static Dictionary<DataType, string> keys;
        
        private SettingValueUtility()
        {
            keys = new Dictionary<DataType, string>() {
                { DataType.Boolean, "False" },
                { DataType.Numeric, "0" },
                { DataType.String, string.Empty }
            };
        }

        public static SettingValueUtility Instance()
        {
            return new SettingValueUtility();
        }

        public string GetDefaultValue(DataType type)
        {
            var isObtained = keys.TryGetValue(type, out var keyval);
            if (!isObtained) return string.Empty;
            return keyval;
        }
    }
}
