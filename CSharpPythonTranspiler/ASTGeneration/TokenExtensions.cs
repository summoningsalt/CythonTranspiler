using static CSharpPythonTranspiler.Tokenization.TokenFactory;

namespace CSharpPythonTranspiler.ASTGeneration;

public static class TokenExtensions
{
    public static bool IsAssignmentOperator(this IToken token)
    {
        return token is EqualsToken or PlusEqualsToken or MinusEqualsToken or MultiplyEqualsToken or DivideEqualsToken;
    }
}