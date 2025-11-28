using System;
using System.Collections.Generic;
using System.Text;

namespace GameLangEngine.lang
{
    public class Lexer
    {
        private readonly string src;
        private int pos = 0;
        private int line = 1;
        private int col = 1;

        public Lexer(string source)
        {
            src = source ?? string.Empty;
        }

        private char Peek() => pos < src.Length ? src[pos] : '\0';
        private char Next() { var c = Peek(); pos++; if (c=='\n') { line++; col=1; } else col++; return c; }
        private bool IsIdent(char c) => char.IsLetter(c) || c=='_' || c>127;
        private bool IsDigit(char c) => char.IsDigit(c);

        public IEnumerable<Token> Tokenize()
        {
            while (true)
            {
                var c = Peek();
                if (c == '\0') { yield return new Token(TokenType.Eof, string.Empty, line, col); yield break; }
                if (char.IsWhiteSpace(c)) { Next(); continue; }
                if (c=='#') { // comment to end of line
                    while (Peek()!='\n' && Peek()!='\0') Next();
                    continue;
                }
                if (IsIdent(c))
                {
                    var sb = new StringBuilder();
                    while (IsIdent(Peek()) || IsDigit(Peek()))
                        sb.Append(Next());
                    var txt = sb.ToString();
                    // keywords simple list
                    if (txt=="sprite"||txt=="map"||txt=="row"||txt=="tile"||txt=="spawn"||txt=="object"||txt=="npc"||txt=="trigger"||txt=="hud"||txt=="end"||txt=="play"||txt=="music"||txt=="trigger")
                        yield return new Token(TokenType.Keyword, txt, line, col);
                    else
                        yield return new Token(TokenType.Identifier, txt, line, col);
                    continue;
                }
                if (IsDigit(c))
                {
                    var sb=new StringBuilder();
                    while (IsDigit(Peek())) sb.Append(Next());
                    yield return new Token(TokenType.Number, sb.ToString(), line, col);
                    continue;
                }
                if (c=='"')
                {
                    Next(); var sb=new StringBuilder();
                    while (Peek()!='\0' && Peek()!='"') { sb.Append(Next()); }
                    if (Peek()=='"') Next();
                    yield return new Token(TokenType.String, sb.ToString(), line, col);
                    continue;
                }
                // symbols
                Next();
                yield return new Token(TokenType.Symbol, c.ToString(), line, col);
            }
        }
    }
}
