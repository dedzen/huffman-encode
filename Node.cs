class Node
{
    public readonly char? ch;
    public readonly int freq;
    public Node? left = null;
    public Node? right = null;
    public Node(char? c, int frequency, Node? r=null, Node? l=null)
    {
        ch = c;
        freq = frequency;
        right = r;
        left =l;
    }


}


