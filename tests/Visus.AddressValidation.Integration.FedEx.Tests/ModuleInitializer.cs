namespace Visus.AddressValidation.Integration.FedEx.Tests;

using DiffEngine;
using JetBrains.Annotations;

[UsedImplicitly]
internal static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        VerifierSettings.UseTextDiffFormat(TextDiffFormat.Compact);
    }
}
