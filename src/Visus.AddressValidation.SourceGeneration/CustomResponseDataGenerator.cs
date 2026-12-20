namespace Visus.AddressValidation.SourceGeneration;

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

/// <summary>
///     An incremental source generator. It generates <c>GetCustomResponseData</c> methods for types whose
///     properties carry <c>CustomResponseDataPropertyAttribute</c>.
/// </summary>
/// <remarks>
///     This generator finds every type with at least one property marked <c>CustomResponseDataPropertyAttribute</c>.
///     For each type, it emits a partial class or record declaration. That declaration implements a method that
///     returns an <see cref="IReadOnlyDictionary{TKey,TValue}">IReadOnlyDictionary&lt;string, object?&gt;</see>.
///     The dictionary maps each property's key to its current value.
/// </remarks>
[Generator]
public sealed class CustomResponseDataGenerator : IIncrementalGenerator
{
    private const string s_customResponseDataPropertyAttribute = "Visus.AddressValidation.CustomResponseDataPropertyAttribute";

    private const string s_getCustomResponseDataMethodName = "GetCustomResponseData";

    /// <summary>
    ///     Registers the incremental generation pipeline.
    /// </summary>
    /// <param name="context">
    ///     The <see cref="IncrementalGeneratorInitializationContext" /> that registers syntax
    ///     providers and source outputs.
    /// </param>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<PropertyInfo?> propertyProvider =
            context.SyntaxProvider.ForAttributeWithMetadataName(
                s_customResponseDataPropertyAttribute,
                static (node, _) => node is PropertyDeclarationSyntax,
                static (ctx, ct) => Transform(ctx, ct)
            );

        IncrementalValueProvider<ImmutableArray<PropertyInfo?>> collected =
            propertyProvider.Where(static w => w is not null)
                            .Collect();

        context.RegisterSourceOutput(
            collected,
            static (spc, properties) => GenerateSource(spc, properties));
    }

    private static SyntaxNodeOrToken[] CreateStringObjectTypeArguments()
    {
        return
        [
            PredefinedType(Token(SyntaxKind.StringKeyword)),
            Token(SyntaxKind.CommaToken),
            NullableType(PredefinedType(Token(SyntaxKind.ObjectKeyword))),
        ];
    }

    private static TypeDeclarationSyntax CreateTypeDeclaration(ContainingTypeInfo info)
    {
        SyntaxTokenList modifiers = TokenList(SyntaxGenerationHelpers.GetAccessibilityTokens(info.Accessibility));

        if ( info.IsSealed )
        {
            modifiers = modifiers.Add(Token(SyntaxKind.SealedKeyword));
        }

        modifiers = modifiers.Add(Token(SyntaxKind.PartialKeyword));

        if ( info.IsRecord )
        {
            return RecordDeclaration(Token(SyntaxKind.RecordKeyword), info.Name)
                  .WithModifiers(modifiers)
                  .WithOpenBraceToken(Token(SyntaxKind.OpenBraceToken))
                  .WithCloseBraceToken(Token(SyntaxKind.CloseBraceToken));
        }

        return ClassDeclaration(info.Name).WithModifiers(modifiers);
    }

    private static void GenerateSource(SourceProductionContext context, ImmutableArray<PropertyInfo?> properties)
    {
        if ( properties.IsDefaultOrEmpty )
        {
            return;
        }

        IEnumerable<IGrouping<string, PropertyInfo>> groups =
            properties.Select(static p => p!.Value)
                      .GroupBy(g => g.ContainingType.FullName, StringComparer.OrdinalIgnoreCase);

        foreach ( IGrouping<string, PropertyInfo>? group in groups )
        {
            string safeKey = StringHelpers.ToSafeFileName(group.Key);

            PropertyInfo first = group.First();
            IReadOnlyList<ContainingTypeInfo> typeChain = SyntaxGenerationHelpers.GetTypeChain(first.ContainingType);

            MethodDeclarationSyntax methodDeclaration =
                MethodDeclaration(GetDictionaryMethodSyntax(), s_getCustomResponseDataMethodName)
                   .AddModifiers(Token(SyntaxKind.PublicKeyword))
                   .NormalizeWhitespace()
                   .WithTrailingTrivia(CarriageReturnLineFeed)
                   .WithBody(Block(SingletonList<StatementSyntax>(GetDictionaryMethodBodySyntax(group))));

            TypeDeclarationSyntax typeDeclaration =
                CreateTypeDeclaration(typeChain[^1])
                   .AddMembers(methodDeclaration);

            for ( int i = typeChain.Count - 2; i >= 0; i-- )
            {
                typeDeclaration = CreateTypeDeclaration(typeChain[i])
                   .AddMembers(typeDeclaration);
            }

            NamespaceDeclarationSyntax namespaceDeclaration =
                NamespaceDeclaration(IdentifierName(first.ContainingType.Namespace))
                   .AddMembers(typeDeclaration);

            CompilationUnitSyntax compilationUnit =
                CompilationUnit()
                   .AddUsings(UsingDirective(IdentifierName("System")), UsingDirective(IdentifierName("System.Collections.Generic")))
                   .AddMembers(namespaceDeclaration)
                   .NormalizeWhitespace();

            compilationUnit = SyntaxGenerationHelpers.AddAutoGeneratedHeader(compilationUnit);

            context.AddSource($"{safeKey}_{s_getCustomResponseDataMethodName}.g.cs", compilationUnit.ToFullString());
        }
    }

    private static ReturnStatementSyntax GetDictionaryMethodBodySyntax(IEnumerable<PropertyInfo> properties)
    {
        GenericNameSyntax dictionaryType = GenericName(Identifier("Dictionary"),
            TypeArgumentList(SeparatedList<TypeSyntax>(CreateStringObjectTypeArguments())));

        ArgumentListSyntax dictionaryArguments =
            ArgumentList()
               .AddArguments(Argument(MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression,
                    IdentifierName(nameof(StringComparer)),
                    IdentifierName(nameof(StringComparer.OrdinalIgnoreCase)))));

        List<AssignmentExpressionSyntax> entities = [];

        foreach ( PropertyInfo property in properties )
        {
            BracketedArgumentListSyntax key =
                BracketedArgumentList(SingletonSeparatedList(Argument(LiteralExpression(SyntaxKind.StringLiteralExpression,
                    Literal(property.Key)))));

            AssignmentExpressionSyntax entity =
                AssignmentExpression(SyntaxKind.SimpleAssignmentExpression,
                    ImplicitElementAccess().WithArgumentList(key),
                    IdentifierName(property.Name));

            entities.Add(entity);
        }

        ObjectCreationExpressionSyntax dictionary =
            ObjectCreationExpression(dictionaryType, dictionaryArguments, null)
               .WithInitializer(InitializerExpression(SyntaxKind.ObjectInitializerExpression,
                    SeparatedList<ExpressionSyntax>(entities)));

        return ReturnStatement(dictionary);
    }

    private static GenericNameSyntax GetDictionaryMethodSyntax()
    {
        return GenericName(Identifier("IReadOnlyDictionary"),
            TypeArgumentList(SeparatedList<TypeSyntax>(CreateStringObjectTypeArguments())));
    }


    private static PropertyInfo? Transform(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if ( context.TargetSymbol is not IPropertySymbol property )
        {
            return null;
        }

        INamedTypeSymbol? containingType = property.ContainingType;
        if ( containingType is null )
        {
            return null;
        }

        AttributeData attributeData = context.Attributes[0];
        string propertyKey;

        if ( attributeData.ConstructorArguments.Length > 0
          && attributeData.ConstructorArguments[0].Value is string s
          && !string.IsNullOrWhiteSpace(s) )
        {
            propertyKey = StringHelpers.ToCamelCase(s);
        }
        else
        {
            propertyKey = StringHelpers.ToCamelCase(property.Name);
        }

        return new PropertyInfo(
            SyntaxGenerationHelpers.BuildContainingTypeInfo(containingType),
            propertyKey,
            property.Name
        );
    }
}
