using System;
using System.Collections.Generic;

namespace GameLangEngine.lang
{
    public abstract record Node;

    public record ProgramNode(List<Node> TopLevel) : Node;

    public record SpriteNode(string Name, string Value) : Node;
    public record MapNode(string Name, List<string> Rows, Dictionary<char,string> TileProps) : Node;
    public record ObjectNode(string Name, Dictionary<string,string> Props) : Node;
    public record SpawnNode(string Name, int X, int Y) : Node;
    public record NpcNode(string Name, int X, int Y, int Health, int Attack) : Node;
    public record TriggerNode(int X, int Y, bool Once, List<string> Lines) : Node;
    public record HudNode(List<string> Items) : Node;
}
