namespace Coengineer.Portal.ApiClient
{
    public class ValidatorPropertyRequiredFactory : ApiValidatorFactory
    {
        public override IApiValidator CreateFactoryInstance()
        {
            return new ValidatorPropertyRequired();
        }
    }
}
