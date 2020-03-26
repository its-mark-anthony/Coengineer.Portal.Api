using AutoMapper;
using Coengineer.Portal.Project.Api;
using Coengineer.Portal.Project.Service;
using LightInject;

namespace Coengineer.Portal.Project.Test
{
    internal class CompositionRoot : ICompositionRoot
    {
        public void Compose(IServiceRegistry serviceRegistry)
        {
            var mapperConfig = new MapperConfiguration(mapperConfigExpression => mapperConfigExpression.AddProfile(typeof(ApiMappingProfile)));
            serviceRegistry.Register(svcFactory => mapperConfig.CreateMapper());

            serviceRegistry.Register<IProjectService, ProjectService>(new PerRequestLifeTime());
        }   
    }
}
