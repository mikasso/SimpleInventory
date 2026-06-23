using Mediator.Net.Context;
using Mediator.Net.Contracts;
using Mediator.Net.Pipeline;

namespace Inventory.API.Mediator
{
    public static class LoggingMiddleware
    {
        public static void UseLogging<TContext>(
            this IPipeConfigurator<TContext> configurator)
            where TContext : IContext<IMessage>
        {
            var loggerFactory = configurator.DependencyScope?.Resolve<ILoggerFactory>()
                ?? throw new InvalidOperationException("DependencyScope or ILoggerFactory is not available");
            var logger = loggerFactory.CreateLogger(typeof(LoggingMiddlewareSpecification<TContext>));
            configurator.AddPipeSpecification(new LoggingMiddlewareSpecification<TContext>(logger));
        }
    }
}
