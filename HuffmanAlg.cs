using System.Collections;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

class HuffmanAlgorithm
{
    public static Node BuildTree(Dictionary<char,int> frequencies)
    {
        PriorityQueue<Node, int> priorityQueue=new PriorityQueue<Node, int>();
        foreach(KeyValuePair<char, int> kv in frequencies)
        {
            priorityQueue.Enqueue(new Node(kv.Key, kv.Value), kv.Value);
        }
        while (priorityQueue.Count != 1)
        {
            Node left = priorityQueue.Dequeue();
            Node right = priorityQueue.Dequeue();
            int fSum = left.freq + right.freq;
            priorityQueue.Enqueue(new Node(null, fSum, right, left), fSum);
        }
        Node root = priorityQueue.Dequeue();
        return root;
    }
    public static void BuildMap(Node root, string representation,ref Dictionary<char, string> map)
    {
        if(root.left is null && root.left is null)
        {
            if (representation.Length == 0)
            {
                map.Add((char)root.ch!, "1");
                return;
            }
            else
            {
                map.Add((char)root.ch!, representation);
                return;
            }
        }
        BuildMap(root.left, representation+"0", ref map);
        BuildMap(root.right!, representation+"1", ref map);
    }
}


class HuffmanEncode
{
    private static Dictionary<char, int> GetFrequency(IEncodable content)
    {
        Dictionary<char, int> result = [];
        foreach (char c in content.Content)
        {
            if (result.ContainsKey(c))
            {
                result[c]++;
            }
            else
            {
                result[c] = 1;
            }
        }
        return result;

    }
    private static (byte[], int, int, Node) EncodeToBytes(IEncodable encodable)
    {
        var frequencies = GetFrequency(encodable);
        Node root = HuffmanAlgorithm.BuildTree(frequencies);
        Dictionary<char, string> StringMap = [];
        HuffmanAlgorithm.BuildMap(root, "", ref StringMap);
        var BitMap = StrMapToBitMap(StringMap); // for optimisation

        List<bool> bits = [];
        List<byte> result = [];

        foreach(char key in frequencies.Keys)
        {
            List<byte> entry = [];
            entry.AddRange(Encoding.UTF8.GetBytes([key]));
            entry.Add(0x00);
            byte[] local_freq = new byte[4]; 
            System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(local_freq, frequencies[key]);
            entry.AddRange(local_freq);
            result.AddRange(entry);
            // entry.AddRange(Encoding.UTF8.GetBytes([key]));
            // result.Add()
        }
        result.Add(0x00);
        foreach(char ch in encodable.Content)
        {
            bits.AddRange(BitMap[ch]);
        }
        int padding = (8 - (bits.Count % 8)) % 8;
        for(int i = 0; i < padding; i++)
        {
            bits.Add(false);
        }
        for (int i = 0; i < bits.Count; i += 8)
        {
            byte currentByte = 0;
            for (int j = 0; j < 8; j++)
            {
                if (bits[i + j])
                {
                    currentByte |= (byte)(1 << (7 - j)); // From stackoverflow
                }
            }
            result.Add(currentByte);
        }
        int unique_chars = frequencies.Keys.Count;
        return (result.ToArray(), padding, unique_chars, root);

    }
    public static Node Encode(IEncodable encodable)
    {

        // FILE structure
        // 1A1A1A1A, int32 padding, 1A1A1A1A,  
        (byte[] bytes, int padding, int unique_chars, Node root) = EncodeToBytes(encodable);
        string writepath = Path.Combine("/home/dedzuka/KSE/cs210/Assignment3/", encodable.writepath);
        using(FileStream fs = File.Open(writepath, FileMode.Create))
        using(BinaryWriter output = new BinaryWriter(fs))
        {
            output.Write(0x1A1A1A1A); // 1-byte header
            output.Write(padding); //4-byte int
            output.Write(0x1A1A1A1A); // 1-byte header
            output.Write(unique_chars);
            output.Write(0x1A1A1A1A); // 1-byte header

        }
        File.AppendAllBytes(writepath, bytes);
        return root;
    }
    private static bool[] ReprToBits(string representation)
    {
        bool[] values = new bool[representation.Length];
        for(int i = 0; i < representation.Length; i++)
        {
            values[i] = representation[i]=='1';
        }
        return values;
    }
    private static Dictionary<char, bool[]> StrMapToBitMap(Dictionary<char, string> original)
    {
        Dictionary<char, bool[]> result = [];
        foreach(char key in original.Keys)
        {
            result[key]=ReprToBits(original[key]);
        }
        return result;
    }
    public static (int,int) CalculateStats(IEncodable encodable)
    {
        var frequencies = GetFrequency(encodable);
        Node root = HuffmanAlgorithm.BuildTree(frequencies);
        Dictionary<char, string> map = [];
        HuffmanAlgorithm.BuildMap(root, "", ref map);

        int mapSize = 0;
        foreach(char key in map.Keys)
        {
            mapSize+=Encoding.UTF8.GetByteCount(map[key]) + Encoding.UTF8.GetByteCount(key.ToString());
        }
        return (Encoding.UTF8.GetByteCount(encodable.Content), mapSize);
    }
    
}

class HuffmanDecode
{
    // private static DecodeFrequencies()
    // {
        
    // }
    private static string DecodeFromBits(bool[] bits, Node root)
    {
        string result = "";
        Node current = root;
        for(int i = 0; i < bits.Length; i++)
        {
            if (!bits[i])
            {
                current = current.left!;
            }
            else
            {
                current = current.right!;
            }
            if (current.left == null && current.right == null) //On leaf
            {
                result += current.ch;
                current = root;
            }
        }
        return result;
        
    }
    public static string Decode(string? filepath=null, byte[]? bytearray=null)
    {
        List<bool> bits = [];
        int padding = 0;
        int unique_chars = 0;
        Dictionary<char, int> frequencies = [];
        Stream fs;
        if (filepath != null)
        {
            fs = File.Open(filepath!, FileMode.Open);
        }
        else
        {
            fs = new MemoryStream(bytearray!);
        }
        using (BinaryReader sr = new BinaryReader(fs))
        {

            // Insane tricks to align bytes...
            for(int i = 0; i < 4; i++)
            {
                byte header = sr.ReadByte()!;
                if (header != 0x1A)
                {
                    throw new Exception();
                }
            }
            padding = sr.ReadInt32();
            for(int i = 0; i < 4; i++)
            {
                byte header = sr.ReadByte()!;
                if (header != 0x1A)
                {
                    throw new Exception();
                }
            }
            unique_chars = sr.ReadInt32();
            for(int i = 0; i < 4; i++)
            {
                byte header = sr.ReadByte()!;
                if (header != 0x1A)
                {
                    throw new Exception();
                }
            }
            for(int i = 0; i < unique_chars; i++)
            {
                char key = (char)sr.ReadByte();   // TODO: non ascii charachters
                char terminator = (char)sr.ReadByte();
                if(terminator!=0x00){throw new Exception();}
                int local_freq = sr.ReadInt32();
                frequencies[key] = local_freq;
            }
            
            if(sr.ReadByte()!=0x00){throw new Exception();}
            while(sr.BaseStream.Position < sr.BaseStream.Length)
            {
                byte b = (byte)sr.BaseStream.ReadByte();
                for(int i = 0; i < 8; i++)
                {
                    bits.Add((b & (1 << (7 - i))) != 0); 
                }
            }
        }
        fs.Close();
        bits.RemoveRange(bits.Count-padding, padding);
        // foreach (char key in frequencies.Keys)
        // {
        //     Console.WriteLine($"{key}: {frequencies[key]}");
        // }
        Node root = HuffmanAlgorithm.BuildTree(frequencies);
        return DecodeFromBits(bits.ToArray(), root);
    }
}