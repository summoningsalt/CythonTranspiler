using static CSharpPythonTranspiler.Tokenization.TokenFactory;

namespace CSharpPythonTranspiler.ASTGeneration;

public static class TokenExtensions
{
    public static bool IsAssignmentOperator(this IToken token)
    {
        return token is EqualsToken or PlusEqualsToken or MinusEqualsToken or MultiplyEqualsToken or DivideEqualsToken;
    }
    
    public static bool IsBooleanOperator(this IToken token)
    {
        return token is EqualsEqualsToken or GreaterThanToken or LessThanToken or GreaterThanOrEqualToken
            or LessThanOrEqualToken or NotEqualToken;
    }
    
    public static bool IsHighBinaryOperator(this IToken token)
    {
        return token is MultiplyToken or DivideToken or ModulusToken or MultiplyEqualsToken or DivideEqualsToken;
    }
    
    public static bool IsLowBinaryOperator(this IToken token)
    {
        return token is PlusToken or MinusToken or PlusEqualsToken or MinusEqualsToken or PlusPlusToken or MinusMinusToken;
    }
}