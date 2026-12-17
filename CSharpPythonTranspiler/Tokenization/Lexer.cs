namespace CSharpPythonTranspiler.Tokenization;

public static class Lexer
{
    public static List<TokenFactory.IToken> Tokenize(string input)
    {
        var tokens = new List<TokenFactory.IToken>();
        var inputSpan = input.AsSpan();
        int line = 1;
        int column = 1;
        
        while(inputSpan.Length > 0)
        {
            TokenFactory.IToken token = TokenFactory.MakeToken(inputSpan, line, column);
            
            if(token is not TokenFactory.Whitespace && token is not TokenFactory.NewLine)
            {
                tokens.Add(token);
            }

            if(token is TokenFactory.NewLine)
            {
                line += token.Value.Length;
                column = 1;
            }
            
            inputSpan = inputSpan.Slice(token.Value.Length);
            column += token.Value.Length;
        }
        
        tokens.Add(new TokenFactory.EndOfFileToken("End Of File", line, column));
        
        return tokens;
    }
}