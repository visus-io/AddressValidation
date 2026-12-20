namespace Visus.AddressValidation.Integration.Ups.Validation;

using AddressValidation.Abstractions;
using AddressValidation.Validation;
using Configuration;
using Microsoft.Extensions.Options;
using Models;
using Resources;

[SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Instantiated by DI container")]
internal sealed class AddressValidationRequestValidator : AbstractAddressValidationRequestValidator<UpsAddressValidationRequest>
{
    private readonly IOptions<UpsServiceOptions> _options;

    private readonly HashSet<string> _supportedDevelopmentRegions = new(StringComparer.OrdinalIgnoreCase)
    {
        "CA",
        "NY",
    };

    public AddressValidationRequestValidator(IOptions<UpsServiceOptions> options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    protected override string ProviderName => "UPS";

    /// <inheritdoc />
    protected override FrozenSet<CountryCode> SupportedCountries => Constants.SupportedCountries;

    protected override ValueTask<bool> PreValidateAsync(UpsAddressValidationRequest instance, ISet<ValidationState> results, CancellationToken cancellationToken = default)
    {
        if ( instance.MaximumCandidateListSize is < 0 or > 50 )
        {
            results.Add(ValidationState.CreateError(Resources.Validation_Field_MustBeBetween,
                nameof(instance.MaximumCandidateListSize),
                0,
                50));

            return ValueTask.FromResult(false);
        }

        if ( _options.Value.ClientEnvironment != ClientEnvironment.DEVELOPMENT )
        {
            return ValueTask.FromResult(true);
        }

        // The shared country check runs before this hook and accepts only US, so no country check is needed here.
        if ( string.IsNullOrWhiteSpace(instance.StateOrProvince)
          || _supportedDevelopmentRegions.Contains(instance.StateOrProvince) )
        {
            return ValueTask.FromResult(true);
        }

        results.Add(ValidationState.CreateError(Resources.Validation_Provider_OnlyValuesSupportedInMode,
            nameof(instance.StateOrProvince),
            string.Join(", ", _supportedDevelopmentRegions.Order(StringComparer.OrdinalIgnoreCase)),
            "UPS",
            ClientEnvironment.DEVELOPMENT));

        return ValueTask.FromResult(false);
    }
}
