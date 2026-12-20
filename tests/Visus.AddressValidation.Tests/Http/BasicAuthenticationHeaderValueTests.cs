namespace Visus.AddressValidation.Tests.Http;

using AddressValidation.Http;

internal sealed class BasicAuthenticationHeaderValueTests
{
    [Test]
    public void Constructor_WhenPasswordIsNull_EncodesEmptyPassword()
    {
        BasicAuthenticationHeaderValue sut = new("client-id", null);

        sut.Parameter.Should().Be(Convert.ToBase64String("client-id:"u8.ToArray()));
    }

    [Test]
    public void Constructor_WhenPasswordIsWhitespace_EncodesEmptyPassword()
    {
        BasicAuthenticationHeaderValue sut = new("client-id", "   ");

        sut.Parameter.Should().Be(Convert.ToBase64String("client-id:"u8.ToArray()));
    }

    [Test]
    public void Constructor_WhenUserNameAndPasswordAreSet_EncodesUtf8CredentialWithBasicScheme()
    {
        BasicAuthenticationHeaderValue sut = new("client-id", "sécret");

        sut.Scheme.Should().Be("Basic");
        sut.Parameter.Should().Be(Convert.ToBase64String("client-id:sécret"u8.ToArray()));
    }

    [Test]
    public void Constructor_WhenUserNameIsNull_ThrowsArgumentNullException()
    {
        Action act = static () => _ = new BasicAuthenticationHeaderValue(null!, "secret");

        act.Should().ThrowExactly<ArgumentNullException>().WithParameterName("username");
    }

    [Test]
    public void Constructor_WhenUserNameIsWhitespace_ThrowsArgumentException()
    {
        Action act = static () => _ = new BasicAuthenticationHeaderValue("   ", "secret");

        act.Should().ThrowExactly<ArgumentException>().WithParameterName("username");
    }
}
