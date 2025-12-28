using System.Collections.Generic;

class Node
{
    public int Id;
    public bool IsAccepting;

    // Переходы: '0' или '1'
    public Dictionary<char, Node> Transitions = new();

    public Node(int id)
    {
        Id = id;
    }
}
