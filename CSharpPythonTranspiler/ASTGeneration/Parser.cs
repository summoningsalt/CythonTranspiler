using CSharpPythonTranspiler.Environment;
using CSharpPythonTranspiler.Tokenization;

namespace CSharpPythonTranspiler.ASTGeneration;

public static class Parser
{
    internal interface INode
    {
        internal int Line { get; }
        internal int Column { get; }
    }

    internal record Statement(int line, int column) : INode
    {
        public int Line { get; } = line;
        public int Column { get; } = column;
    }
    internal record Expression(int line, int column) : INode
    {
        public int Line { get; } = line;
        public int Column { get; } = column;
    }

    internal struct NodeData
    {
        internal INode node;
        internal int tokenLength;

        internal NodeData(INode node, int tokenLength)
        {
            this.node = node;
            this.tokenLength = tokenLength;
        }
    }

    internal static List<INode> ParseTokens(IEnumerable<TokenFactory.IToken> tokens)
    {
        var tokenArray = tokens.ToArray();
        var tokenSpan = tokenArray.AsSpan();
        return ParseTokens(tokenSpan);
    }

    internal static List<INode> ParseTokens(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        var AST = new List<INode>();
        while(tokens[0] is not TokenFactory.EndOfFileToken token)
        {
            NodeData data = ParseIntoNode(tokens);
            AST.Add(data.node);
            tokens = tokens.Slice(data.tokenLength);
        }
        
        return AST;
    }

    private static NodeData ParseIntoNode(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        NodeDataFactory nodeCreator = TokenTypeFactoryMap[tokens[0].GetType()];
        return nodeCreator.Invoke(tokens);
    }
    
    internal delegate NodeData NodeDataFactory(ReadOnlySpan<TokenFactory.IToken> tokens);
    
    // only tokens that mark the start of statements here
    private static readonly Dictionary<Type, NodeDataFactory> TokenTypeFactoryMap = new()
    {
        [typeof(TokenFactory.IdentifierToken)] = ExpressionParser.GenerateAssignmentExpression,
    };

    internal static Dictionary<string, int> TypeDictionary { get; } = BuiltInTypes.TypeNames;
}