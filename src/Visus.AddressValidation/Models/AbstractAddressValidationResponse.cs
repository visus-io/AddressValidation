namespace Visus.AddressValidation.Models;

using System.Collections.ObjectModel;
using Abstractions;
using Validation;

/// <summary>
///     Base class for implementing an <see cref="IAddressValidationResponse" />.
/// </summary>
public abstract class AbstractAddressValidationResponse : IAddressValidationResponse
{
    /// <summary>
    ///     Initializes a new instance of <see cref="AbstractAddressValidationResponse" />.
    /// </summary>
    /// <param name="validationResult">
    ///     The current <see cref="IValidationResult" />, or <see langword="null" /> if no validation ran.
    /// </param>
    protected AbstractAddressValidationResponse(IValidationResult? validationResult = null)
    {
        if ( validationResult is null )
        {
            return;
        }

        Errors = ToMessageSet(validationResult.Errors);
        Warnings = ToMessageSet(validationResult.Warnings);
    }

    /// <inheritdoc />
    public IReadOnlySet<string> Errors { get; } = ReadOnlySet<string>.Empty;

    /// <inheritdoc />
    public IReadOnlySet<string> Warnings { get; } = ReadOnlySet<string>.Empty;

    /// <inheritdoc />
    public IReadOnlySet<string> AddressLines { get; init; } = ReadOnlySet<string>.Empty;

    /// <inheritdoc />
    public string? CityOrTown { get; init; }

    /// <inheritdoc />
    public CountryCode Country { get; init; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, object?> CustomResponseData { get; init; } = ReadOnlyDictionary<string, object?>.Empty;

    /// <inheritdoc />
    public bool? IsResidential { get; init; }

    /// <inheritdoc />
    public string? PostalCode { get; init; }

    /// <inheritdoc />
    public string? StateOrProvince { get; init; }

    /// <inheritdoc />
    public IReadOnlyList<IAddressValidationResponse> Suggestions { get; init; } = [];

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is AbstractAddressValidationResponse other
            && AddressValidationResponseEqualityComparer.Default.Equals(this, other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        int addressLinesHash = AddressLines.Aggregate(
            0,
            (current, addressLine) => current ^ StringComparer.OrdinalIgnoreCase.GetHashCode(addressLine)
        );

        HashCode hashCode = new();
        hashCode.Add(addressLinesHash);
        hashCode.Add(CityOrTown, StringComparer.OrdinalIgnoreCase);
        hashCode.Add((int)Country);
        hashCode.Add(IsResidential);
        hashCode.Add(PostalCode, StringComparer.OrdinalIgnoreCase);
        hashCode.Add(StateOrProvince, StringComparer.OrdinalIgnoreCase);

        return hashCode.ToHashCode();
    }

    private static ReadOnlySet<string> ToMessageSet(IReadOnlySet<ValidationState> states)
    {
        if ( states.Count == 0 )
        {
            return ReadOnlySet<string>.Empty;
        }

        HashSet<string> messages = new(states.Count, StringComparer.OrdinalIgnoreCase);
        foreach ( ValidationState state in states )
        {
            messages.Add(state.Message);
        }

        return messages.AsReadOnly();
    }
}

/// <summary>
///     Base class for implementing an <see cref="IAddressValidationResponse" /> backed by a specific API response type.
/// </summary>
/// <typeparam name="TResponse">
///     The type of API response the provider returns.
/// </typeparam>
public abstract class AbstractAddressValidationResponse<TResponse>
    : AbstractAddressValidationResponse where TResponse : class
{
    /// <summary>
    ///     Initializes a new instance of <see cref="AbstractAddressValidationResponse{TResponse}" />.
    /// </summary>
    /// <param name="response">The API response from the provider.</param>
    /// <param name="validationResult">
    ///     The current <see cref="IValidationResult" />, or <see langword="null" /> if no validation ran.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="response" /> is <see langword="null" />.
    /// </exception>
    protected AbstractAddressValidationResponse(TResponse response, IValidationResult? validationResult = null) : base(validationResult)
    {
        ArgumentNullException.ThrowIfNull(response);
    }
}
