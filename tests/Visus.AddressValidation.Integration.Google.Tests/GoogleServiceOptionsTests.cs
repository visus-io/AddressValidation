namespace Visus.AddressValidation.Integration.Google.Tests;

using System.ComponentModel.DataAnnotations;
using AddressValidation.Abstractions;
using AwesomeAssertions.Execution;
using Configuration;
using Microsoft.Extensions.Options;

internal sealed class GoogleServiceOptionsTests
{
    [Test]
    [Arguments(ClientEnvironment.DEVELOPMENT)]
    [Arguments(ClientEnvironment.PRODUCTION)]
    public void AuthenticationUri_WhenClientEnvironmentIsNotSandbox_ReturnsProductionAuthenticationUri(ClientEnvironment environment)
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = environment;
        sut.AuthenticationUriOverride = new Uri("http://localhost:9001");

        sut.AuthenticationUri.Should().Be(new Uri("https://oauth2.googleapis.com/token"));
    }

    [Test]
    public void AuthenticationUri_WhenClientEnvironmentIsSandbox_ReturnsAuthenticationUriOverride()
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.AuthenticationUriOverride = new Uri("http://localhost:9001");

        sut.AuthenticationUri.Should().Be(new Uri("http://localhost:9001"));
    }

    [Test]
    [Arguments(ClientEnvironment.DEVELOPMENT, "https://addressvalidation.googleapis.com")]
    [Arguments(ClientEnvironment.PRODUCTION, "https://addressvalidation.googleapis.com")]
    public void EndpointUri_WhenClientEnvironmentIsNotSandbox_ReturnsEnvironmentEndpoint(ClientEnvironment environment, string expectedUri)
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = environment;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri(expectedUri));
    }

    [Test]
    public void EndpointUri_WhenClientEnvironmentIsSandbox_ReturnsEndpointUriOverride()
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        sut.EndpointUri.Should().Be(new Uri("http://localhost:9000"));
    }

    [Test]
    public void OptionsValidator_WhenOptionsAreValid_ReturnsSuccess()
    {
        ValidateOptionsResult result = new GoogleServiceOptionsValidator().Validate(null, ValidOptions());

        result.Succeeded.Should().BeTrue();
    }

    [Test]
    [Arguments(nameof(GoogleServiceOptions.PrivateKey))]
    [Arguments(nameof(GoogleServiceOptions.ProjectId))]
    [Arguments(nameof(GoogleServiceOptions.ServiceAccountEmail))]
    public void OptionsValidator_WhenRequiredValueIsEmpty_ReturnsFailure(string propertyName)
    {
        GoogleServiceOptions options = ValidOptions();
        SetEmpty(options, propertyName);

        ValidateOptionsResult result = new GoogleServiceOptionsValidator().Validate(null, options);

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
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.DEVELOPMENT;

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsProduction_ReturnsNoErrors()
    {
        GoogleServiceOptions sut = ValidOptions();

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndAuthenticationUriOverrideIsNull_ReturnsValidationError()
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        List<ValidationResult> results = Validate(sut);

        results.Should().ContainSingle()
               .Which.MemberNames.Should().Contain(nameof(GoogleServiceOptions.AuthenticationUriOverride));
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndBothUriOverridesAreNull_ReturnsTwoValidationErrors()
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;

        List<ValidationResult> results = Validate(sut);

        results.Should().HaveCount(2);
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndBothUriOverridesAreSet_ReturnsNoErrors()
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.AuthenticationUriOverride = new Uri("http://localhost:9001");
        sut.EndpointUriOverride = new Uri("http://localhost:9000");

        List<ValidationResult> results = Validate(sut);

        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_WhenClientEnvironmentIsSandboxAndEndpointUriOverrideIsNull_ReturnsValidationError()
    {
        GoogleServiceOptions sut = ValidOptions();
        sut.ClientEnvironment = ClientEnvironment.SANDBOX;
        sut.AuthenticationUriOverride = new Uri("http://localhost:9001");

        List<ValidationResult> results = Validate(sut);

        results.Should().ContainSingle()
               .Which.MemberNames.Should().Contain(nameof(GoogleServiceOptions.EndpointUriOverride));
    }

    private static void SetEmpty(GoogleServiceOptions options, string propertyName)
    {
        _ = propertyName switch
        {
            nameof(GoogleServiceOptions.PrivateKey) => options.PrivateKey = string.Empty,
            nameof(GoogleServiceOptions.ProjectId) => options.ProjectId = string.Empty,
            nameof(GoogleServiceOptions.ServiceAccountEmail) => options.ServiceAccountEmail = string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(propertyName), propertyName, null),
        };
    }

    private static List<ValidationResult> Validate(GoogleServiceOptions options)
    {
        return [..options.Validate(new ValidationContext(options)),];
    }

    private static GoogleServiceOptions ValidOptions()
    {
        return new GoogleServiceOptions
        {
            ProjectId = "test-project",
            ServiceAccountEmail = "test@example.iam.gserviceaccount.com",
            PrivateKey = "test-private-key",
        };
    }
}
