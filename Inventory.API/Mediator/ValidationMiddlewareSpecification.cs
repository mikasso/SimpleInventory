using FluentValidation;
using Mediator.Net;
using Mediator.Net.Context;
using Mediator.Net.Contracts;
using Mediator.Net.Pipeline;

namespace Inventory.API.Mediator
{
    public class ValidationMiddlewareSpecification<TContext> : IPipeSpecification<TContext>
        where TContext : IContext<IMessage>
    {
        private readonly IDependencyScope _dependencyScope;

        public ValidationMiddlewareSpecification(IDependencyScope dependencyScope)
        {
            _dependencyScope = dependencyScope;
        }

        public bool ShouldExecute(TContext context, CancellationToken cancellationToken) => true;

        public async Task BeforeExecute(TContext context, CancellationToken cancellationToken)
        {
            var message = context.Message;
            var messageType = message.GetType();

            var validatorType = typeof(IValidator<>).MakeGenericType(messageType);
            var validator = _dependencyScope.Resolve(validatorType) as IValidator;

            if (validator != null)
            {
                var validationContextType = typeof(ValidationContext<>).MakeGenericType(messageType);
                var validationContext = (IValidationContext)Activator.CreateInstance(validationContextType, message)!;
                var result = await validator.ValidateAsync(validationContext, cancellationToken);

                if (!result.IsValid)
                {
                    throw new ValidationException(result.Errors);
                }
            }
        }

        public Task Execute(TContext context, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task AfterExecute(TContext context, CancellationToken cancellationToken) => Task.CompletedTask;

        public void OnException(Exception ex, TContext context)
        {
        }

        Task IPipeSpecification<TContext>.OnException(Exception ex, TContext context) => Task.CompletedTask;
    }
}
