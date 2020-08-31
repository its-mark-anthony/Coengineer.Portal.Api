using System.Collections.Generic;

namespace Coengineer.Portal.Shared
{
    public class CommonUtility
    {
        public static IEnumerable<DataOperator> GetGroupRequiredOperators()
        {
            return new List<DataOperator>()
            {
                DataOperator.Sum,
                DataOperator.Average,
                DataOperator.Percentage,
                DataOperator.Minimum,
                DataOperator.Maximum
            };
        }
    }
}
