using System.Net.Mime;
using System.Text;

interface IEncodable
{
    string Content{get;}
    int chars{get;}
    string writepath{get;}
}
class StringReader: IEncodable
{
    public string Content{get;}
    public int chars{get;}
    public string writepath{get;}
    public StringReader(string content, string filename_)
    {
        chars=content.Length;
        Content = content;
        writepath = filename_;
    }
}
class FileReader: IEncodable
{
    public string Content{get;}
    public int chars{get;}
    public string writepath{get;}

    public FileReader(string filename, string writepath_)
    {
        Content = File.ReadAllText(filename);
        chars = Content.Length;
        writepath = writepath_;
    }
}