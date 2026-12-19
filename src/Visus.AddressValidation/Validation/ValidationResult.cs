namespace Visus.AddressValidation.Validation;

using System.Collections.ObjectModel;

internal sealed class ValidationResult : IValidationResult
{
    public ValidationResult(IReadOnlySet<ValidationState> states)
    {
        ArgumentNullException.ThrowIfNull(states);

        HashSet<ValidationState> errors = [];
        HashSet<ValidationState> warnings = [];

        foreach ( ValidationState state in states )
        {
            switch ( state.Severity )
            {
                case ValidationSeverity.ERROR:
                    errors.Add(state);
                    break;
                case ValidationSeverity.WARNING:
                    warnings.Add(state);
                    break;
            }
        }

        Errors = errors.Count == 0 ? ReadOnlySet<ValidationState>.Empty : errors.AsReadOnly();
        Warnings = warnings.Count == 0 ? ReadOnlySet<ValidationState>.Empty : warnings.AsReadOnly();
    }

    public IReadOnlySet<ValidationState> Errors { get; }

    public bool HasErrors => Errors.Count > 0;

    public bool HasWarnings => Warnings.Count > 0;

    public IReadOnlySet<ValidationState> Warnings { get; }
}
