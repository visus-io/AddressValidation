namespace Visus.AddressValidation.Integration.Ups.Tests;

using System.ComponentModel.DataAnnotations;
using AddressValidation.Abstractions;
using AwesomeAssertions.Execution;
using Configuration;
using Microsoft.Extensions.Options;

internal sealed class UpsServiceOptionsTests
{
    [Test]
    [Arguments(ClientEnvironment.DEVELOPMENT, "https://wwwcie.ups.com")]
    [Arguments(ClientEnvironment.PRODUCTION, "https://onlinetools.ups.com")]
    public void EndpointUri_WhenClientEnvironmentIsNotSandbox_ReturnsEnvironmentEndpoint(ClientEnvironment environment, string expectedUri)
    {
        UpsServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = environment;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri(expectedUri));
    }

    [Test]
    public void EndpointUri_WhenClientEnvironmentIsSandbox_ReturnsEndpointUriOverride()
    {
        UpsServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri("http://localhost:9000"));
    }

    [Test]
    public void OptionsValidator_WhenOptionsAreValid_ReturnsSuccess()
    {
        ValidateOptionsResult result = new UpsServiceOptionsValidator().Validate(null, ValidOptions());

        result.Succeeded.Should().BeTrue();
    }

    [Test]
    [Arguments(nameof(UpsServiceOptions.AccountNumber))]
    [Arguments(nameof(UpsServiceOptions.ClientId))]
    [Arguments(nameof(UpsServiceOptions.ClientSecret))]
    public void OptionsValidator_WhenRequiredValueIsEmpty_ReturnsFailure(string propertyName)
    {
        UpsServiceOptions options = ValidOptions();
        SetEmpty(options, propertyName);

        ValidateOptionsResult result = new UpsServiceOptionsValidator().Validate(null, options);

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
        UpsServiceOptions sut = ValidOptions();

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsProduction_ReturnsNoErrors()
    {
        UpsServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.PRODUCTION;

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndEndpointUriOverrideIsNull_ReturnsValidationError()
    {
        UpsServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;

        List<ValidationResult> results = Validate(sut);

        results.Should().ContainSingle()
               .Which.MemberNames.Should().Contain(nameof(UpsServiceOptions.EndpointUriOverride));
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndEndpointUriOverrideIsSet_ReturnsNoErrors()
    {
        UpsServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    private static void SetEmpty(UpsServiceOptions options, string propertyName)
    {
        _ = propertyName switch
        {
            nameof(UpsServiceOptions.AccountNumber) => options.AccountNumber = string.Empty,
            nameof(UpsServiceOptions.ClientId) => options.ClientId = string.Empty,
            nameof(UpsServiceOptions.ClientSecret) => options.ClientSecret = string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(propertyName), propertyName, null),
        };
    }

    private static List<ValidationResult> Validate(UpsServiceOptions options)
    {
        return [..options.Validate(new ValidationContext(options)),];
    }

    private static UpsServiceOptions ValidOptions()
    {
        return new UpsServiceOptions
        {
            AccountNumber = "test-account-number",
            ClientId = "test-client-id",
            ClientSecret = "test-client-secret",
        };
    }
}
