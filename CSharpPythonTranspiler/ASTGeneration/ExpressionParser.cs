using CSharpPythonTranspiler.ASTGeneration.TreeNodes;
using CSharpPythonTranspiler.Tokenization;
namespace CSharpPythonTranspiler.ASTGeneration;

public static class ExpressionParser
{
    internal static Parser.NodeData GenerateAssignmentExpression(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        // todo: implement better grammar, such as members
        if(tokens[0] is not TokenFactory.IdentifierToken t)
        {
            return GenerateConditionalExpression(tokens);
        }

        Parser.NodeData left = GenerateAssignmentExpression(tokens);

        if(!tokens[left.tokenLength].IsAssignmentOperator())
        {
            return left;
        }
        
        string operand = tokens[left.tokenLength].Value;
        Parser.NodeData right = GenerateArrayExpression(tokens.Slice(left.tokenLength + 1));
        return new Parser.NodeData(
            new AssignmentExpression(left.node, right.node, operand, t.Line, t.Column),
            left.tokenLength + 1 + right.tokenLength
        );
    }
    
    internal static Parser.NodeData GenerateConditionalExpression(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        Parser.NodeData left = GenerateArrayExpression(tokens);

        if(!tokens[left.tokenLength].IsBooleanOperator())
        {
            return left;
        }
        
        string operand = tokens[left.tokenLength].Value;
        Parser.NodeData right = GenerateArrayExpression(tokens.Slice(left.tokenLength + 1));
        return new Parser.NodeData(
            new ConditionalExpression(left.node, right.node, operand, tokens[0].Line, tokens[0].Column),
            left.tokenLength + 1 + right.tokenLength
        );
    }
    
    internal static Parser.NodeData GenerateArrayExpression(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.OpenBraceToken || tokens[0] is not TokenFactory.OpenBracketToken)
        {
            return GenerateBinaryExpression(tokens);
        }

        List<Parser.NodeData> items = new();
        while(tokens[0] is not TokenFactory.CloseBraceToken)
        {
            Parser.NodeData item = GenerateArrayExpression(tokens);
            items.Add(item);
            tokens = tokens.Slice(item.tokenLength);
        }

        return new Parser.NodeData(
            new ArrayExpression(items.Select(i => i.node), tokens[0].Line, tokens[0].Column),
            1 + items.Sum(i => i.tokenLength) + 1
        );
    }
    
    internal static Parser.NodeData GenerateBinaryExpression(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        Parser.NodeData expr = GenerateMultiplicativeExpression(tokens);
        int tokensUsed = expr.tokenLength;
        while(tokens[tokensUsed].IsHighBinaryOperator())
        {
            Parser.NodeData item = GenerateBinaryExpression(tokens);
            expr.node = new BinaryExpression(expr.node, item.node, tokens[tokensUsed + item.tokenLength].Value, tokens[tokensUsed].Line, tokens[tokensUsed].Column);
            tokensUsed += item.tokenLength;
        }

        return expr;
    }
    
    internal static Parser.NodeData GenerateMultiplicativeExpression(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        Parser.NodeData expr = GenerateNumericLiteral(tokens);
        int tokensUsed = expr.tokenLength;
        while(tokens[tokensUsed].IsLowBinaryOperator())
        {
            Parser.NodeData item = GenerateBinaryExpression(tokens);
            expr.node = new BinaryExpression(expr.node, item.node, tokens[tokensUsed + item.tokenLength].Value, tokens[tokensUsed].Line, tokens[tokensUsed].Column);
            tokensUsed += item.tokenLength;
        }

        return expr;
    }
    
    // catch-all for ints and floats
    internal static Parser.NodeData GenerateNumericLiteral(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.NumericLiteralToken t)
        {
            return GenerateIdentifierLiteral(tokens);
        }

        if(t.Value.Contains(".") || t.Value.EndsWith("f"))
        {
            return new Parser.NodeData(
                new FloatLiteralExpression(float.Parse(t.Value), t.Line, t.Column),
                1
            );
        }
        
        return new Parser.NodeData(
            new IntegerLiteralExpression(int.Parse(t.Value), t.Line, t.Column),
            1
        );
    }
    
    internal static Parser.NodeData GenerateIdentifierLiteral(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.IdentifierToken t)
        {
            return GenerateBooleanLiteral(tokens);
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

    internal static Parser.NodeData GenerateStringLiteral(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.StringLiteralToken t)
        {
            return GenerateCharLiteral(tokens);
        }
        
        return new Parser.NodeData(
            new StringLiteralExpression(t.Value.Substring(1, t.Value.Length - 2), tokens[0].Line, tokens[0].Column),
            1
        );
    }
    
    internal static Parser.NodeData GenerateCharLiteral(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.CharLiteralToken t)
        {
            return GenerateBooleanLiteral(tokens);
        }
        
        return new Parser.NodeData(
            new CharLiteralExpression(t.Value.ToCharArray().First(), tokens[0].Line, tokens[0].Column),
            1
        );
    }
    
    internal static Parser.NodeData GenerateBooleanLiteral(ReadOnlySpan<TokenFactory.IToken> tokens)
    {
        if(tokens[0] is not TokenFactory.TrueToken or TokenFactory.FalseToken)
        {
            // make error more verbose later
            throw new Exception();
        }

        TokenFactory.IToken token = tokens[0];
        return new Parser.NodeData(
            new BooleanLiteralExpression(token is TokenFactory.TrueToken, tokens[0].Line, tokens[0].Column),
            1
        );
    }
}