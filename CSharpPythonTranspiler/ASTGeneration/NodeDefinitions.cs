namespace CSharpPythonTranspiler.ASTGeneration.TreeNodes;

// note that, when finished, you should order these from high to low precedence

internal record AssignmentExpression(Parser.Expression left, Parser.Expression right, string operatorString, int line, int column)
    : Parser.Expression(line, column)
{
    internal Parser.Expression Left { get; set; } = left;
    internal Parser.Expression Right { get; set; } = right;
    internal string Operator { get; set; } = operatorString;
}

internal record IntegerLiteralExpression(int value, int line, int column)
    : Parser.Expression(line, column)
{
    internal int Value { get; set; } = value;
}

internal record FloatLiteralExpression(float value, int line, int column)
    : Parser.Expression(line, column)
{
    internal float Value { get; set; } = value;
}

internal record IdentifierSymbolExpression(string value, int line, int column)
    : Parser.Expression(line, column)
{
    internal string Value { get; set; } = value;
}

internal record TypeSymbolExpression(string value, int typeID, int line, int column)
    : Parser.Expression(line, column)
{
    internal string Value { get; set; } = value;
    internal int TypeID { get; set; } = typeID;
}