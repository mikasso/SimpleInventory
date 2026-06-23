using Mediator.Net.Context;
using Mediator.Net.Contracts;
using Mediator.Net.Pipeline;

namespace Inventory.API.Mediator
{
    public class LoggingMiddlewareSpecification<TContext> : IPipeSpecification<TContext>
        where TContext : IContext<IMessage>
    {
        private readonly ILogger _logger;

        public LoggingMiddlewareSpecification(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool ShouldExecute(TContext context, CancellationToken cancellationToken) => true;

        public Task BeforeExecute(TContext context, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Processing message: {MessageType}", context.Message.GetType().Name);
            return Task.CompletedTask;
        }

        public Task Execute(TContext context, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public Task AfterExecute(TContext context, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Completed processing: {MessageType}", context.Message.GetType().Name);
            return Task.CompletedTask;
        }

        public void OnException(Exception ex, TContext context)
        {
            _logger.LogError(ex, "Error processing message: {MessageType}", context.Message.GetType().Name);
            throw ex;
        }

        Task IPipeSpecification<TContext>.OnException(Exception ex, TContext context)
        {
            _logger.LogError(ex, "Error processing message: {MessageType}", context.Message.GetType().Name);
            throw ex;
        }
    }
}
