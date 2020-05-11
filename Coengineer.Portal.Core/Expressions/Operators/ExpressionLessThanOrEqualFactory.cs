using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class ExpressionLessThanOrEqualFactory<TEntity> : ExpressionOperatorFactory<TEntity>
    {
        public override IExpressionOperator<TEntity> CreateFactoryInstance(IList<KeyValuePair<string, object>> rawObjects)
        {
            var propertiesTable = CreateExpressionProperties(rawObjects);
            return new ExpressionLessThanOrEqual<TEntity>(propertiesTable);
        }
    }
}
