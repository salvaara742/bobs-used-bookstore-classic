using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using System;
using System.IO;
using Autofac;
using Autofac.Integration.Owin;




[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                var config = new NLog.Config.LoggingConfiguration();

                // Configure targets
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");
                config.AddTarget(consoleTarget);
                config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

                var fileTarget = new NLog.Targets.FileTarget("file")
                {
                    FileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "bookstore-${shortdate}.log"),
                    Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}${exception:format=toString}"
                };
                config.AddTarget(fileTarget);
                config.AddRule(LogLevel.Debug, LogLevel.Fatal, fileTarget);

                // Apply configuration
                LogManager.Configuration = config;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Configuration setup logic
                // This is a placeholder implementation
                Console.WriteLine("Configuring application settings...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring settings: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Create and configure a container
                var builder = new ContainerBuilder();

                // Register dependencies
                // TODO: Add your service registrations here

                // Build the container
                var container = builder.Build();

                // Set the dependency resolver
                app.UseAutofacMiddleware(container);

                Console.WriteLine("Dependency injection configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Authentication configuration logic
                // This is a placeholder implementation
                Console.WriteLine("Configuring authentication...");

                // TODO: Add your authentication setup here
                // Example: app.UseOpenIdConnectAuthentication(...);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
            }
        }
    }


    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}