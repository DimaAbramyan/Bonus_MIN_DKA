using System;
using System.Collections.Generic;
using System.Linq;

class DFA
{
    public Node Start;
    private List<Node> states = new();
    private int nextId = 0;

    public DFA()
    {
        Start = NewState(false);
    }

    private Node NewState(bool accepting)
    {
        var n = new Node(nextId++) { IsAccepting = accepting };
        states.Add(n);
        return n;
    }

    public void AddString(string s, bool accept)
    {
        Node cur = Start;

        foreach (char c in s)
        {
            if (c != '0' && c != '1')
                throw new Exception("Алфавит только {0,1}");

            if (!cur.Transitions.TryGetValue(c, out Node next))
            {
                next = NewState(false);
                cur.Transitions[c] = next;
            }

            cur = next;
        }

        cur.IsAccepting = accept;
    }

    public DFA Minimize()
    {
        var alphabet = new[] { '0', '1' };

        // P — текущее разбиение
        var P = new HashSet<HashSet<Node>>
        {
            new HashSet<Node>(states.Where(s => s.IsAccepting)),
            new HashSet<Node>(states.Where(s => !s.IsAccepting))
        }.Where(s => s.Count > 0).ToHashSet();

        // W — очередь разбиений
        var W = new Queue<HashSet<Node>>(P);

        while (W.Count > 0)
        {
            var A = W.Dequeue();

            foreach (char c in alphabet)
            {
                // X = { q | δ(q, c) ∈ A }
                var X = new HashSet<Node>(
                    states.Where(q =>
                        q.Transitions.TryGetValue(c, out Node to) &&
                        A.Contains(to))
                );

                var newP = new HashSet<HashSet<Node>>();

                foreach (var Y in P)
                {
                    var inter = new HashSet<Node>(Y.Intersect(X));
                    var diff = new HashSet<Node>(Y.Except(X));

                    if (inter.Count > 0 && diff.Count > 0)
                    {
                        newP.Add(inter);
                        newP.Add(diff);

                        if (W.Any(w => w.SetEquals(Y)))
                        {
                            W = new Queue<HashSet<Node>>(W.Where(w => !w.SetEquals(Y)));
                            W.Enqueue(inter);
                            W.Enqueue(diff);
                        }
                        else
                        {
                            W.Enqueue(inter.Count <= diff.Count ? inter : diff);
                        }
                    }
                    else
                    {
                        newP.Add(Y);
                    }
                }

                P = newP;
            }
        }

        return BuildMinimized(P);
    }

    private DFA BuildMinimized(HashSet<HashSet<Node>> partitions)
    {
        var result = new DFA();
        result.states.Clear();

        var map = new Dictionary<Node, Node>();

        foreach (var block in partitions)
        {
            bool acc = block.Any(n => n.IsAccepting);
            var newNode = new Node(result.nextId++) { IsAccepting = acc };
            result.states.Add(newNode);

            foreach (var old in block)
                map[old] = newNode;
        }

        result.Start = map[Start];

        foreach (var old in states)
        {
            var from = map[old];
            foreach (var (c, to) in old.Transitions)
            {
                from.Transitions[c] = map[to];
            }
        }

        return result;
    }

    
    public void Print()
    {
        foreach (var s in states)
        {
            if (s == Start)
                Console.Write("-> ");
            else
                Console.Write("   ");

            Console.Write($"q{s.Id}");

            if (s.IsAccepting)
                Console.Write(" (final)");

            Console.Write(": ");

            foreach (var (c, to) in s.Transitions)
                Console.Write($"{c}->q{to.Id} ");

            Console.WriteLine();
        }
    }

}
