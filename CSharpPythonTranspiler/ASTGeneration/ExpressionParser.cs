using CSharpPythonTranspiler.ASTGeneration.TreeNodes;
using CSharpPythonTranspiler.Tokenization;
namespace CSharpPythonTranspiler.ASTGeneration;

public static class ExpressionParser
{
    internal static Parser.NodeData GenerateAssignmentExpression(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        // todo: implement better grammar, such as members
        if(tokens[0] is not TokenFactory.IdentifierToken)
        {
            return GenerateArrayExpression(tokens);
        }

        int tokensPassed = 0;
        List<Parser.NodeData> leftNodes = new();
        do
        {
            var left = GenerateAssignmentExpression(tokens);
            leftNodes.Add(left);
            tokensPassed += left.tokenLength;
        } while(tokens[tokensPassed] is TokenFactory.CommaToken);
        
        string operand = tokens[tokensPassed++].Value;
        Parser.NodeData right = GenerateArrayExpression(tokens.Slice(tokensPassed));
    }
    
    internal static Parser.NodeData GenerateArrayExpression(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.OpenBraceToken || tokens[0] is not TokenFactory.OpenBracketToken)
        {
            return GenerateBinaryExpression(tokens);
        }
        
        throw new NotImplementedException();
    }
    
    // catch-all for ints and floats
    internal static Parser.NodeData GenerateNumericLiteral(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.NumericLiteralToken)
        {
            return ;
        }
        
        throw new NotImplementedException();
    }
    
    internal static Parser.NodeData GenerateIdentifierLiteral(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.IdentifierToken t)
        {
            // make error more verbose later
            throw new Exception();
        }

        if(Parser.TypeDictionary.ContainsKey(t.Value))
        {
            return new Parser.NodeData(
                new TypeSymbolExpression(t.Value, Parser.TypeDictionary[t.Value], t.Line, t.Column),
                1
            );
        }
        
        return new Parser.NodeData(
            new IdentifierSymbolExpression(t.Value, t.Line, t.Column),
            1
        );
    }
}