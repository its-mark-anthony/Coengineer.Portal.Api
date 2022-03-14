using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Core
{
    public static class ServiceExtension
    {
        /// <summary>
        /// Registers all services as scoped provided on TService
        /// </summary>
        /// <param name="services">Services instance</param>
        /// <param name="assemblyName">Assembly name to be registered (this should be Dll / namespace name)</param>
        public static void RegisterScopedServices<TService>(
            this IServiceCollection services,
            string assemblyName)
        {
            var assembly = AppDomain.CurrentDomain.Load(assemblyName);
            var types = assembly.GetTypes().Where(p => typeof(TService).IsAssignableFrom(p)).ToArray();

            var addScopedMethod = typeof(ServiceCollectionServiceExtensions)
                .GetMethods()
                .FirstOrDefault(method =>
                    method.Name == "AddScoped" &&
                    method.IsGenericMethod == true &&
                    method.GetGenericArguments().Count() == 2);

            var allInterfaces = types?.Where(type => type.IsInterface).ToList();
            var allClasses = types?.Where(type => !type.IsInterface).ToList();

            var servicesMap = new Dictionary<Type, Type>();
            allInterfaces.ForEach(serviceInterface =>
            {
                var serviceClass = allClasses.Find(serviceClass => serviceClass.IsAssignableTo(serviceInterface));
                if (serviceClass == null) { return; }
                servicesMap.Add(serviceInterface, serviceClass);
            });

            foreach (var serviceInfo in servicesMap)
            {
                var method = addScopedMethod.MakeGenericMethod(new[] { serviceInfo.Key, serviceInfo.Value });
                method.Invoke(services, new[] { services });
            }
        }

        public static void RegisterHttpClientServices<THttpClient>(
            this IServiceCollection services,
            string assemblyName)
        {
            var assembly = AppDomain.CurrentDomain.Load(assemblyName);
            var types = assembly.GetTypes().Where(p => typeof(THttpClient).IsAssignableFrom(p)).ToArray();

            var addHttpClientMethod = typeof(HttpClientFactoryServiceCollectionExtensions)
                .GetMethods()
                .FirstOrDefault(method =>
                    method.Name == "AddHttpClient" &&
                    method.IsGenericMethod == true &&
                    method.GetGenericArguments().Count() == 2);

            var allInterfaces = types?.Where(type => type.IsInterface).ToList();
            var allClasses = types?.Where(type => !type.IsInterface).ToList();

            var servicesMap = new Dictionary<Type, Type>();
            allInterfaces.ForEach(serviceInterface =>
            {
                var serviceClass = allClasses.Find(serviceClass => serviceClass.IsAssignableTo(serviceInterface));
                if (serviceClass == null) { return; }
                servicesMap.Add(serviceInterface, serviceClass);
            });

            foreach (var serviceInfo in servicesMap)
            {
                var method = addHttpClientMethod.MakeGenericMethod(new[] { serviceInfo.Key, serviceInfo.Value });
                method.Invoke(services, new[] { services });
            }
        }
    }
}
