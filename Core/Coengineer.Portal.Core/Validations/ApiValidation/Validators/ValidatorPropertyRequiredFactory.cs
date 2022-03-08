namespace Coengineer.Portal.Core
{
    public class ValidatorPropertyRequiredFactory : ApiValidatorFactory
    {
        public override IApiValidator CreateFactoryInstance()
        {
            return new ValidatorPropertyRequired();
        }
    }
}
