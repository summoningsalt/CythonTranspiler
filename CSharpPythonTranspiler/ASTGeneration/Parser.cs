using CSharpPythonTranspiler.Tokenization;
using Microsoft.CodeAnalysis.CSharp;

namespace CSharpPythonTranspiler.ASTGeneration;

public static class Parser
{
    internal interface INode {}
    
    internal static List<INode> ParseTokens(IEnumerable<TokenFactory.IToken> tokens)
    {
        var tokenArray = tokens.ToArray();
        var tokenSpan = tokenArray.AsSpan();
        return ParseTokens(tokenSpan);
    }
    
    internal static List<INode> ParseTokens(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        throw new NotImplementedException();
    }
    
    private static INode ParseIntoNode(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        throw new NotImplementedException();
    }