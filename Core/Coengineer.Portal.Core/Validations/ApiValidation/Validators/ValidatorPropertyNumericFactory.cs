namespace Coengineer.Portal.Core
{
    public class ValidatorPropertyNumericFactory : ApiValidatorFactory
    {
        public override IApiValidator CreateFactoryInstance()
        {
            return new ValidatorPropertyNumeric();
        }
    }
}
