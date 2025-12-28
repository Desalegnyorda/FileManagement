using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FileManagement.Application.Behaviors
{
    /// <summary>
    /// Global validation behavior for MediatR commands.
    /// Automatically triggers FluentValidation for valid request types.
    /// Prevents validation on unsupported types (like tuples or primitive parameters).
    /// </summary>
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        private readonly ILogger<ValidationBehavior<TRequest, TResponse>> _logger;

        public ValidationBehavior(
            IEnumerable<IValidator<TRequest>> validators,
            ILogger<ValidationBehavior<TRequest, TResponse>> logger)
        {
            _validators = validators ?? throw new ArgumentNullException(nameof(validators));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            // ✅ Skip validation for tuple-based requests (Fixes your Upload error)
            if (request.GetType().IsValueType && request.GetType().Name.Contains("ValueTuple"))
            {
                _logger.LogDebug("Skipping validation for tuple request: {Type}", typeof(TRequest).Name);
                return await next();
            }

            // ✅ Skip if no validators exist
            if (!_validators.Any())
            {
                _logger.LogDebug("No validators found for {CommandName}", typeof(TRequest).Name);
                return await next();
            }

            _logger.LogInformation("Validating command {CommandName}: {@Request}",
                typeof(TRequest).Name, request);

            var context = new ValidationContext<TRequest>(request);

            // ✅ Run all validators asynchronously & in parallel
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken))
            );

            // ✅ Collect errors
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .ToList();

            // ✅ Throw if validation failed
            if (failures.Count > 0)
            {
                _logger.LogWarning(
                    "Validation failed for {CommandName}. Errors: {@Errors}",
                    typeof(TRequest).Name,
                    failures.Select(x => x.ErrorMessage)
                );

                throw new ValidationException(failures);
            }

            _logger.LogInformation("Validation succeeded for {CommandName}", typeof(TRequest).Name);

            return await next();
        }
    }
}
