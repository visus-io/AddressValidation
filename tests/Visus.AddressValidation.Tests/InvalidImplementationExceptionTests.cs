namespace Visus.AddressValidation.Tests;

internal sealed class InvalidImplementationExceptionTests
{
    private const int s_corEInvalidOperation = unchecked((int)0x80131509);

    [Test]
    public void DefaultConstructor_SetsDefaultMessageAndHResult()
    {
        InvalidImplementationException exception = new();

        exception.Message.Should().Be("Exception of type 'Visus.AddressValidation.InvalidImplementationException' was thrown.");
        exception.InnerException.Should().BeNull();
        exception.HResult.Should().Be(s_corEInvalidOperation);
    }

    [Test]
    public void MessageAndInnerExceptionConstructor_SetsBoth()
    {
        InvalidOperationException inner = new("inner");
        InvalidImplementationException exception = new("outer", inner);

        exception.Message.Should().Be("outer");
        exception.InnerException.Should().BeSameAs(inner);
        exception.HResult.Should().Be(s_corEInvalidOperation);
    }

    [Test]
    public void MessageConstructor_SetsMessageAndHResult()
    {
        InvalidImplementationException exception = new("test message");

        exception.Message.Should().Be("test message");
        exception.HResult.Should().Be(s_corEInvalidOperation);
    }
}
