namespace GameLangEngine.lang
{
    public enum TokenType
    {
        Identifier,
        Number,
        String,
        Keyword,
        Symbol,
        Eof
    }

    public record Token(TokenType Type, string Text, int Line, int Column);
}
