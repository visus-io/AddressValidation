namespace Visus.AddressValidation.Integration.FedEx.Tests;

using System.ComponentModel.DataAnnotations;
using AddressValidation.Abstractions;
using AwesomeAssertions.Execution;
using Configuration;
using Microsoft.Extensions.Options;

internal sealed class FedExServiceOptionsTests
{
    [Test]
    [Arguments(ClientEnvironment.DEVELOPMENT, "https://apis-sandbox.fedex.com")]
    [Arguments(ClientEnvironment.PRODUCTION, "https://apis.fedex.com")]
    public void EndpointUri_WhenClientEnvironmentIsNotSandbox_ReturnsEnvironmentEndpoint(ClientEnvironment environment, string expectedUri)
    {
        FedExServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = environment;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri(expectedUri));
    }

    [Test]
    public void EndpointUri_WhenClientEnvironmentIsSandbox_ReturnsEndpointUriOverride()
    {
        FedExServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri("http://localhost:9000"));
    }

    [Test]
    public void OptionsValidator_WhenOptionsAreValid_ReturnsSuccess()
    {
        ValidateOptionsResult result = new FedExServiceOptionsValidator().Validate(null, ValidOptions());

        result.Succeeded.Should().BeTrue();
    }

    [Test]
    [Arguments(nameof(FedExServiceOptions.AccountNumber))]
    [Arguments(nameof(FedExServiceOptions.ClientId))]
    [Arguments(nameof(FedExServiceOptions.ClientSecret))]
    public void OptionsValidator_WhenRequiredValueIsEmpty_ReturnsFailure(string propertyName)
    {
        FedExServiceOptions options = ValidOptions();
        SetEmpty(options, propertyName);

        ValidateOptionsResult result = new FedExServiceOptionsValidator().Validate(null, options);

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
        FedExServiceOptions sut = ValidOptions();

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsProduction_ReturnsNoErrors()
    {
        FedExServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.PRODUCTION;

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndEndpointUriOverrideIsNull_ReturnsValidationError()
    {
        FedExServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;

        List<ValidationResult> results = Validate(sut);

        results.Should().ContainSingle()
               .Which.MemberNames.Should().Contain(nameof(FedExServiceOptions.EndpointUriOverride));
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndEndpointUriOverrideIsSet_ReturnsNoErrors()
    {
        FedExServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenLocaleIsUnsupportedBcp47Tag_ReturnsValidationError()
    {
        FedExServiceOptions sut = ValidOptions();
        sut.Locale = "xx-XX";

        List<ValidationResult> results = Validate(sut);

        results.Should().ContainSingle()
               .Which.MemberNames.Should().Contain(nameof(FedExServiceOptions.Locale));
    }

    [Test]
    public void Validate_WhenLocaleIsValidBcp47Tag_ReturnsNoErrors()
    {
        FedExServiceOptions sut = ValidOptions();
        sut.Locale = "en-US";

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    private static void SetEmpty(FedExServiceOptions options, string propertyName)
    {
        _ = propertyName switch
        {
            nameof(FedExServiceOptions.AccountNumber) => options.AccountNumber = string.Empty,
            nameof(FedExServiceOptions.ClientId) => options.ClientId = string.Empty,
            nameof(FedExServiceOptions.ClientSecret) => options.ClientSecret = string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(propertyName), propertyName, null),
        };
    }

    private static List<ValidationResult> Validate(FedExServiceOptions options)
    {
        return [..options.Validate(new ValidationContext(options)),];
    }

    private static FedExServiceOptions ValidOptions()
    {
        return new FedExServiceOptions
        {
            AccountNumber = "test-account",
            ClientId = "test-client-id",
            ClientSecret = "test-client-secret",
        };
    }
}
