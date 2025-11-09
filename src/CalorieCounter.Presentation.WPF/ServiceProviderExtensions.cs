using System;
using Microsoft.Extensions.DependencyInjection;

namespace CalorieCounter.Presentation.WPF
{
    public static class ServiceProviderExtensions
    {
        public static IServiceProvider GetServiceProvider(this System.Windows.Application app)
        {
            if (app is App wpfApp)
            {
                return wpfApp.GetServiceProvider(); // Используем публичный метод
            }
            throw new InvalidOperationException("Service provider is not available");
        }
    }
}