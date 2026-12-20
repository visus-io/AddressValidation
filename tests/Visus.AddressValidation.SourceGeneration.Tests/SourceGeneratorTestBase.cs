namespace Visus.AddressValidation.SourceGeneration.Tests;

using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

internal abstract class SourceGeneratorTestBase
{
    protected abstract IEnumerable<Type> RequiredAssemblies { get; }

    private IEnumerable<MetadataReference> AssemblyReferencesForCodeGen =>
        AppDomain.CurrentDomain
                 .GetAssemblies()
                 .Concat(new[]
                  {
                      typeof(Binder),
                  }.Concat(RequiredAssemblies).Select(s => s.Assembly))
                 .Distinct()
                 .Where(w => !w.IsDynamic)
                 .Select(s => MetadataReference.CreateFromFile(s.Location));

    protected Task VerifyGenerateSourcesAsync(string source, params IIncrementalGenerator[] generators)
    {
        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(source, CSharpParseOptions.Default);

        CSharpCompilation compilation = CSharpCompilation.Create(
            "compilation",
            [syntaxTree,],
            AssemblyReferencesForCodeGen,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        CSharpGeneratorDriver driver = CSharpGeneratorDriver.Create(generators);
        GeneratorDriver runner = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out ImmutableArray<Diagnostic> generatorDiagnostics);

        generatorDiagnostics.Should().BeEmpty();
        outputCompilation.GetDiagnostics()
                         .Where(d => d.Severity == DiagnosticSeverity.Error)
                         .Should()
                         .BeEmpty("the generated source must compile without relying on implicit usings");

        SettingsTask verify = Verify(runner);

        return verify;
    }
}
