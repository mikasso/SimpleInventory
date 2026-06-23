using Mediator.Net.Context;
using Mediator.Net.Contracts;
using Mediator.Net.Pipeline;

namespace Inventory.API.Mediator
{

    public static class ValidationMiddleware
    {
        public static void UseValidation<TContext>(this IPipeConfigurator<TContext> configurator)
            where TContext : IContext<IMessage>
        {
            configurator.AddPipeSpecification(new ValidationMiddlewareSpecification<TContext>(configurator.DependencyScope));
        }
    }
}
