namespace Visus.AddressValidation.SourceGeneration.Tests;

using DiffEngine;
using JetBrains.Annotations;

[UsedImplicitly]
internal static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        VerifySourceGenerators.Initialize();
        VerifierSettings.UseTextDiffFormat(TextDiffFormat.Compact);
    }
}
