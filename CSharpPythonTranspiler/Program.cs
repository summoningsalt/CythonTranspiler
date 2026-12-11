using CSharpPythonTranspiler.Lexer;

namespace CSharpPythonTranspiler;

class Program
{
    // rewrite later to turn into a library
    static void Main(string[] args)
    {
        List<TokenFactory.IToken> tokens = Lexer.Lexer.Tokenize("class Test {");

        foreach(var token in tokens)
        {
            Console.WriteLine(token);
        }
    }
}