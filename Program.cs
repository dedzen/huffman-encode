class Program
{
    static void Main(string[] args)
    {
        string read_from = "sherlock.txt";
        string write_to = "sherlock.hf";
        IEncodable encodable = new FileReader(read_from, write_to);
        (int original_size, int tree_size) = HuffmanAlgorithm.CalculateStats(encodable);
        var root = HuffmanAlgorithm.Encode(encodable);
        int encoded_size = File.ReadAllBytes(write_to).Length;
        // Console.Write(HuffmanAlgorithm.Decode(write_to, root));
        Console.Write($"(In bytes) Original size: {original_size}, tree size: {tree_size}, file size: {encoded_size}\nRatio: {((float)tree_size+(float)encoded_size)/(float)original_size}");
    }
}