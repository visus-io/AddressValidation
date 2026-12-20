namespace Visus.AddressValidation.Integration.PitneyBowes.Tests;

using System.ComponentModel.DataAnnotations;
using AddressValidation.Abstractions;
using AwesomeAssertions.Execution;
using Configuration;
using Microsoft.Extensions.Options;

internal sealed class PitneyBowesServiceOptionsTests
{
    [Test]
    [Arguments(ClientEnvironment.DEVELOPMENT, "https://shipping-api-sandbox.pitneybowes.com/")]
    [Arguments(ClientEnvironment.PRODUCTION, "https://shipping-api.pitneybowes.com/")]
    public void EndpointUri_WhenClientEnvironmentIsNotSandbox_ReturnsEnvironmentEndpoint(ClientEnvironment environment, string expectedUri)
    {
        PitneyBowesServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = environment;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri(expectedUri));
    }

    [Test]
    public void EndpointUri_WhenClientEnvironmentIsSandbox_ReturnsEndpointUriOverride()
    {
        PitneyBowesServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri("http://localhost:9000"));
    }

    [Test]
    public void OptionsValidator_WhenOptionsAreValid_ReturnsSuccess()
    {
        ValidateOptionsResult result = new PitneyBowesServiceOptionsValidator().Validate(null, ValidOptions());

        result.Succeeded.Should().BeTrue();
    }

    [Test]
    [Arguments(nameof(PitneyBowesServiceOptions.ApiKey))]
    [Arguments(nameof(PitneyBowesServiceOptions.ApiSecret))]
    [Arguments(nameof(PitneyBowesServiceOptions.DeveloperId))]
    public void OptionsValidator_WhenRequiredValueIsEmpty_ReturnsFailure(string propertyName)
    {
        PitneyBowesServiceOptions options = ValidOptions();
        SetEmpty(options, propertyName);

        ValidateOptionsResult result = new PitneyBowesServiceOptionsValidator().Validate(null, options);

        using ( new AssertionScope() )
        {
            result.Failed.Should().BeTrue();
            result.Failures.Should().ContainSingle()
                  .Which.Should().Be($"{propertyName}: The {propertyName} field is required.");
        }
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsDevelopment_ReturnsNoErrors()
    {
        PitneyBowesServiceOptions sut = ValidOptions();

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsProduction_ReturnsNoErrors()
    {
        PitneyBowesServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.PRODUCTION;

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndEndpointUriOverrideIsNull_ReturnsValidationError()
    {
        PitneyBowesServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;

        List<ValidationResult> results = Validate(sut);

        results.Should().ContainSingle()
               .Which.MemberNames.Should().Contain(nameof(PitneyBowesServiceOptions.EndpointUriOverride));
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndEndpointUriOverrideIsSet_ReturnsNoErrors()
    {
        PitneyBowesServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    private static void SetEmpty(PitneyBowesServiceOptions options, string propertyName)
    {
        _ = propertyName switch
        {
            nameof(PitneyBowesServiceOptions.ApiKey) => options.ApiKey = string.Empty,
            nameof(PitneyBowesServiceOptions.ApiSecret) => options.ApiSecret = string.Empty,
            nameof(PitneyBowesServiceOptions.DeveloperId) => options.DeveloperId = string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(propertyName), propertyName, null),
        };
    }

    private static List<ValidationResult> Validate(PitneyBowesServiceOptions options)
    {
        return [..options.Validate(new ValidationContext(options)),];
    }

    private static PitneyBowesServiceOptions ValidOptions()
    {
        return new PitneyBowesServiceOptions
        {
            ApiKey = "test-api-key",
            ApiSecret = "test-api-secret",
            DeveloperId = "test-developer-id",
        };
    }
}
