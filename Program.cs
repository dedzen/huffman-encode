class Program
{
    const string help = @"Huffman encoder/decoder. Example usage:
hf h - help
hf e input.txt output.hf - encodes normal text to compressed binary
hf d input.hf output.txt - decodes compressed binary to text file
hd d input.hf - print decoded content
cat input.hf | hf d - same as above
cat input.txt | hf e output.hf - encodes piped stdin to a file";
    static void Main(string[] args)
    {

        if (args.Length == 0)
        {
            Console.WriteLine(help);
            // string read_from = "sherlock.txt";
            // string write_to = "sherlock.hf";
            // IEncodable encodable = new FileReader(read_from, write_to);
            // (int original_size, int tree_size) = HuffmanEncode.CalculateStats(encodable);
            // var root = HuffmanEncode.Encode(encodable);
            // int encoded_size = File.ReadAllBytes(write_to).Length;
            // Console.Write(HuffmanDecode.Decode(write_to));
            // Console.Write($"(In bytes) Original size: {original_size}, tree size: {tree_size}, file size: {encoded_size}\nRatio: {((float)tree_size+(float)encoded_size)/(float)original_size}");
        }
        else if (args.Length == 1)
        {
            if (Console.IsInputRedirected && args[0]=="d")
            {
                List<byte> to_decode = [];
                using(Stream stdin = Console.OpenStandardInput())
                {
                    byte[] buffer = new byte[2024];
                    int bytes = 0;
                    while ((bytes = stdin.Read(buffer, 0, buffer.Length)) > 0) {
                        to_decode.AddRange(buffer.Take(bytes));
                    }
                }
                Console.WriteLine(HuffmanDecode.Decode(bytearray:to_decode.ToArray()));
            }
            else if (args[0] == "h")
            {
                Console.WriteLine(help);
            }
            else
            {
                Console.WriteLine("Either redirect the input or specify an input file");
            }
        }
        else if(args.Length == 2)
        {
            if (args[0] == "d")
            {
                if (Path.Exists(args[1]))
                {
                    Console.WriteLine(HuffmanDecode.Decode(args[1]));
                }
                else
                {
                    Console.WriteLine("File not found");
                }
            }
            else if (args[0]=="e" && Console.IsInputRedirected)
            {
                string input = Console.In.ReadToEnd();
                IEncodable encodable = new StringReader(input, args[1]);
                HuffmanEncode.Encode(encodable);
    
            }
        }
        else if (args.Length == 3)
        {
            if (args[0] == "d")
            {
                if (Path.Exists(args[1]))
                {
                    File.WriteAllText(args[2], HuffmanDecode.Decode(args[1]));
                }
                else
                {
                    Console.WriteLine("File not found");
                }
            }
            else if (args[0] == "e")
            {
                if (Path.Exists(args[1]))
                {
                    IEncodable encodable = new FileReader(args[1] ,args[2]);
                    HuffmanEncode.Encode(encodable);
                }
                else
                {
                    Console.WriteLine("File not found");
                }
            }
        }
    }
        
}