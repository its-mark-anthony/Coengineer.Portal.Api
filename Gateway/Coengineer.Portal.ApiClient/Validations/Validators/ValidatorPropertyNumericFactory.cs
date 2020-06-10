namespace Coengineer.Portal.ApiClient
{
    public class ValidatorPropertyNumericFactory : ApiValidatorFactory
    {
        public override IApiValidator CreateFactoryInstance()
        {
            return new ValidatorPropertyNumeric();
        }
    }
}
