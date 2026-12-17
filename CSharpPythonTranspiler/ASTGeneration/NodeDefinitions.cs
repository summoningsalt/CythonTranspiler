namespace CSharpPythonTranspiler.ASTGeneration.TreeNodes;

// note that, when finished, you should order these from high to low precedence

internal record AssignmentExpression(Parser.INode left, Parser.INode right, string operatorString, int line, int column)
    : Parser.Expression(line, column)
{
    internal Parser.INode Left { get; } = left;
    internal Parser.INode Right { get; } = right;
    internal string Operator { get; } = operatorString;
}

internal record BinaryExpression(Parser.INode left, Parser.INode right, string operatorString, int line, int column)
    : Parser.Expression(line, column)
{
    internal Parser.INode Left { get; } = left;
    internal Parser.INode Right { get; } = right;
    internal string Operator { get; } = operatorString;
}

internal record ConditionalExpression(Parser.INode left, Parser.INode right, string operatorString, int line, int column)
    : BinaryExpression(left, right, operatorString, line, column) {}

internal record ArrayExpression(IEnumerable<Parser.INode> items, int line, int column)
    : Parser.Expression(line, column)
{
    internal IEnumerable<Parser.INode> Items { get; } = items;
}

internal record IntegerLiteralExpression(int value, int line, int column)
    : Parser.Expression(line, column)
{
    internal int Value { get; } = value;
}

internal record FloatLiteralExpression(float value, int line, int column)
    : Parser.Expression(line, column)
{
    internal float Value { get; } = value;
}

internal record IdentifierSymbolExpression(string value, int line, int column)
    : Parser.Expression(line, column)
{
    internal string Value { get; } = value;
}

internal record TypeSymbolExpression(string value, int typeID, int line, int column)
    : Parser.Expression(line, column)
{
    internal string Value { get; } = value;
    internal int TypeID { get; } = typeID;
}

internal record StringLiteralExpression(string value, int line, int column)
    : Parser.Expression(line, column)
{
    internal string Value { get; } = value;
}

internal record CharLiteralExpression(char value, int line, int column)
    : Parser.Expression(line, column)
{
    internal char Value { get; } = value;
}

internal record BooleanLiteralExpression(bool value, int line, int column)
    : Parser.Expression(line, column)
{
    internal bool Value { get; } = value;
}

