/* Implementation design credit to: Nikita Ulianov
 * https://github.com/NikitaUlianov123/C-Flat_Compiler/blob/main/Compiler/Compiler/Token.cs
 *
 * i stink at regex mb
 */

using System.Text.RegularExpressions;

namespace CSharpPythonTranspiler.Tokenization;

public static class TokenFactory
{
    public interface IToken
    {
        public string Value { get; }
        public int Line { get; }
        public int Column { get; }
    }

    internal static IToken MakeToken(ReadOnlySpan<char> source, int row, int column)
    {
        foreach(var pattern in TokenPatternMap)
        {
            Regex regex = new(pattern.Key, RegexOptions.Compiled);
            Regex.ValueMatchEnumerator enumerator = regex.EnumerateMatches(source);
            
            if(enumerator.MoveNext())
            {
                return pattern.Value.Invoke(source.Slice(enumerator.Current.Index, enumerator.Current.Length).ToString(), row, column);
            }
        }
        
        return new ErrorToken(source.ToString(), row, column);
    }
    
    // order matters in the dictionary, higher entries are higher in precedence
    private static readonly Dictionary<string, Func<string, int, int, IToken>> TokenPatternMap = new()
    {
        [@"^[\n\r]+"] = (s, l, c) => new NewLine(s, l, c),
        [@"^[\s]+"] = (s, l, c) => new Whitespace(s, l, c),
        [@"^//.*(?:\n|\r)"] = (s, l, c) => new CommentToken(s, l, c),
        
        ////////// keywords
        [@"^for\b"] = (s, l, c) => new ForToken(s, l, c),
        [@"^foreach\b"] = (s, l, c) => new ForEachToken(s, l, c),
        [@"^while\b"] = (s, l, c) => new WhileToken(s, l, c),
        [@"^do\b"] = (s, l, c) => new DoToken(s, l, c),
        [@"^in\b"] = (s, l, c) => new InToken(s, l, c),
        [@"^var\b"] = (s, l, c) => new VarToken(s, l, c),
        [@"^and\b"] = (s, l, c) => new AndToken(s, l, c),
        [@"^or\b"] = (s, l, c) => new OrToken(s, l, c),
        [@"^not\b"] = (s, l, c) => new NotToken(s, l, c),
        [@"^is\b"] = (s, l, c) => new IsToken(s, l, c),
        [@"^true\b"] = (s, l, c) => new TrueToken(s, l, c),
        [@"^false\b"] = (s, l, c) => new FalseToken(s, l, c),
        [@"^return\b"] = (s, l, c) => new ReturnToken(s, l, c),
        // modifiers
        [@"^private\b"] = (s, l, c) => new PrivateToken(s, l, c),
        [@"^internal\b"] = (s, l, c) => new InternalToken(s, l, c),
        [@"^public\b"] = (s, l, c) => new PublicToken(s, l, c),
        [@"^static\b"] = (s, l, c) => new StaticToken(s, l, c),
        [@"^const\b"] = (s, l, c) => new ConstToken(s, l, c),
        [@"^readonly\b"] = (s, l, c) => new ReadonlyToken(s, l, c),
        [@"^abstract\b"] = (s, l, c) => new AbstractToken(s, l, c),
        [@"^virtual\b"] = (s, l, c) => new VirtualToken(s, l, c),
        [@"^void\b"] = (s, l, c) => new VoidToken(s, l, c),
        // object types
        [@"^new\b"] = (s, l, c) => new NewKeywordToken(s, l, c),
        [@"^class\b"] = (s, l, c) => new ClassToken(s, l, c),
        [@"^struct\b"] = (s, l, c) => new StructToken(s, l, c),
        [@"^interface\b"] = (s, l, c) => new InterfaceToken(s, l, c),
        [@"^record\b"] = (s, l, c) => new RecordToken(s, l, c),
        // global keywords
        [@"^using\b"] = (s, l, c) => new UsingToken(s, l, c),
        [@"^pragma\b"] = (s, l, c) => new PragmaToken(s, l, c),
        
        ////////// grouping symbols
        [@"^\("] = (s, l, c) => new OpenParenthesesToken(s, l, c),
        [@"^\)"] = (s, l, c) => new CloseParenthesesToken(s, l, c),
        [@"^\{"] = (s, l, c) => new OpenBraceToken(s, l, c),
        [@"^\}"] = (s, l, c) => new CloseBraceToken(s, l, c),
        [@"^\["] = (s, l, c) => new OpenBracketToken(s, l, c),
        [@"^\]"] = (s, l, c) => new CloseBracketToken(s, l, c),
        [@"^\,"] = (s, l, c) => new CommaToken(s, l, c),
        [@"^\."] = (s, l, c) => new DotToken(s, l, c),
        [@"^\;"] = (s, l, c) => new SemicolonToken(s, l, c),
        [@"^\:"] = (s, l, c) => new ColonToken(s, l, c),
        ////////// operators
        [@"^=="] = (s, l, c) => new EqualsEqualsToken(s, l, c),
        [@"^!="] = (s, l, c) => new NotEqualToken(s, l, c),
        [@"^="] = (s, l, c) => new EqualsToken(s, l, c),
        [@"^\+="] = (s, l, c) => new PlusEqualsToken(s, l, c),
        [@"^-="] = (s, l, c) => new MinusEqualsToken(s, l, c),
        [@"^\*="] = (s, l, c) => new MultiplyEqualsToken(s, l, c),
        [@"^/="] = (s, l, c) => new DivideEqualsToken(s, l, c),
        [@"^=>"] = (s, l, c) => new ArrowToken(s, l, c),
        // equality operators
        [@"^>="] = (s, l, c) => new GreaterThanOrEqualToken(s, l, c),
        [@"^>"] = (s, l, c) => new GreaterThanToken(s, l, c),
        [@"^<="] = (s, l, c) => new LessThanOrEqualToken(s, l, c),
        [@"^<"] = (s, l, c) => new LessThanToken(s, l, c),
        // bool operators
        [@"^!"] = (s, l, c) => new ExclamationMarkToken(s, l, c),
        [@"^&&"] = (s, l, c) => new AndSymbolToken(s, l, c),
        [@"^\|\|"] = (s, l, c) => new OrSymbolToken(s, l, c),
        // Math operators
        [@"^\+\+"] = (s, l, c) => new PlusPlusToken(s, l, c),
        [@"^\+"] = (s, l, c) => new PlusToken(s, l, c),
        [@"^--"] = (s, l, c) => new MinusMinusToken(s, l, c),
        [@"^-"] = (s, l, c) => new MinusToken(s, l, c),
        [@"^\*"] = (s, l, c) => new MultiplyToken(s, l, c),
        [@"^/"] = (s, l, c) => new DivideToken(s, l, c),
        [@"^%\b"] = (s, l, c) => new ModulusToken(s, l, c),
        
        [@"^[\d.]+f?"] = (s, l, c) => new NumericLiteralToken(s, l, c),
        [@"^""(?:[^""\\]|\\.)*"""] = (s, l, c) => new StringLiteralToken(s, l, c),
        [@"^'(?:[^'\\]|\\.)'"] = (s, l, c) => new CharLiteralToken(s, l, c),
        
        [@"^(?:[a-z]|[A-Z]|[0-9]|_)+"] = (s, l, c) => new IdentifierToken(s, l, c),
    };
    
    internal record NewLine(string Value, int Line, int Column) : IToken;
    internal record Whitespace(string Value, int Line, int Column) : IToken;
    internal record CommentToken(string Value, int Line, int Column) : IToken;

    internal record ForToken(string Value, int Line, int Column) : IToken;
    internal record ForEachToken(string Value, int Line, int Column) : IToken;
    internal record WhileToken(string Value, int Line, int Column) : IToken;
    internal record DoToken(string Value, int Line, int Column) : IToken;
    internal record InToken(string Value, int Line, int Column) : IToken;
    internal record VarToken(string Value, int Line, int Column) : IToken;
    internal record AndToken(string Value, int Line, int Column) : IToken;
    internal record OrToken(string Value, int Line, int Column) : IToken;
    internal record NotToken(string Value, int Line, int Column) : IToken;
    internal record IsToken(string Value, int Line, int Column) : IToken;
    internal record TrueToken(string Value, int Line, int Column) : IToken;
    internal record FalseToken(string Value, int Line, int Column) : IToken;
    internal record ReturnToken(string Value, int Line, int Column) : IToken;
    // modifiers
    internal record PrivateToken(string Value, int Line, int Column) : IToken;
    internal record InternalToken(string Value, int Line, int Column) : IToken;
    internal record PublicToken(string Value, int Line, int Column) : IToken;
    internal record StaticToken(string Value, int Line, int Column) : IToken;
    internal record ConstToken(string Value, int Line, int Column) : IToken;
    internal record ReadonlyToken(string Value, int Line, int Column) : IToken;
    internal record AbstractToken(string Value, int Line, int Column) : IToken;
    internal record VirtualToken(string Value, int Line, int Column) : IToken;
    internal record VoidToken(string Value, int Line, int Column) : IToken;
    // object types
    internal record NewKeywordToken(string Value, int Line, int Column) : IToken;
    internal record ClassToken(string Value, int Line, int Column) : IToken;
    internal record StructToken(string Value, int Line, int Column) : IToken;
    internal record InterfaceToken(string Value, int Line, int Column) : IToken;
    internal record RecordToken(string Value, int Line, int Column) : IToken;
    // global keywords
    internal record UsingToken(string Value, int Line, int Column) : IToken;
    internal record PragmaToken(string Value, int Line, int Column) : IToken;
    
    // ()
    internal record OpenParenthesesToken(string Value, int Line, int Column) : IToken;
    internal record CloseParenthesesToken(string Value, int Line, int Column) : IToken;
    // []
    internal record OpenBracketToken(string Value, int Line, int Column) : IToken;
    internal record CloseBracketToken(string Value, int Line, int Column) : IToken;
    // {}
    internal record OpenBraceToken(string Value, int Line, int Column) : IToken;
    internal record CloseBraceToken(string Value, int Line, int Column) : IToken;
    internal record CommaToken(string Value, int Line, int Column) : IToken;
    internal record DotToken(string Value, int Line, int Column) : IToken;
    internal record SemicolonToken(string Value, int Line, int Column) : IToken;
    internal record ColonToken(string Value, int Line, int Column) : IToken;
    
    internal record EqualsToken(string Value, int Line, int Column) : IToken;
    internal record PlusEqualsToken(string Value, int Line, int Column) : IToken;
    internal record MinusEqualsToken(string Value, int Line, int Column) : IToken;
    internal record MultiplyEqualsToken(string Value, int Line, int Column) : IToken;
    internal record DivideEqualsToken(string Value, int Line, int Column) : IToken;
    internal record ArrowToken(string Value, int Line, int Column) : IToken;
    internal record EqualsEqualsToken(string Value, int Line, int Column) : IToken;
    internal record GreaterThanOrEqualToken(string Value, int Line, int Column) : IToken;
    internal record GreaterThanToken(string Value, int Line, int Column) : IToken;
    internal record LessThanOrEqualToken(string Value, int Line, int Column) : IToken;
    internal record LessThanToken(string Value, int Line, int Column) : IToken;
    internal record NotEqualToken(string Value, int Line, int Column) : IToken;
    internal record ExclamationMarkToken(string Value, int Line, int Column) : IToken;
    internal record AndSymbolToken(string Value, int Line, int Column) : IToken;
    internal record OrSymbolToken(string Value, int Line, int Column) : IToken;
    
    internal record PlusPlusToken(string Value, int Line, int Column) : IToken;
    internal record PlusToken(string Value, int Line, int Column) : IToken;
    internal record MinusMinusToken(string Value, int Line, int Column) : IToken;
    internal record MinusToken(string Value, int Line, int Column) : IToken;
    internal record MultiplyToken(string Value, int Line, int Column) : IToken;
    internal record DivideToken(string Value, int Line, int Column) : IToken;
    internal record ModulusToken(string Value, int Line, int Column) : IToken;
    
    internal record NumericLiteralToken(string Value, int Line, int Column) : IToken;
    internal record StringLiteralToken(string Value, int Line, int Column) : IToken;
    internal record CharLiteralToken(string Value, int Line, int Column) : IToken;
    
    internal record IdentifierToken(string Value, int Line, int Column) : IToken;
    
    internal record ErrorToken(string Value, int Line, int Column) : IToken;
    internal record EndOfFileToken(string Value, int Line, int Column) : IToken;
    
}