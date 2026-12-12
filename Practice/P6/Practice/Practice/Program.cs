IPlayable[] instruments = {
    new Guitar(),
    new Piano(),
    new Drum()
};
foreach (var i in instruments)
{
    i.Play();
}

TextDocument doc = new TextDocument();
doc.Read("data.txt");
doc.Write("data.txt", "Привет, мир!");
doc.Save();

IDocumentExporter[] exporters =
{
    new TxtExporter(),
    new PdfExporter()
};
foreach (var e in exporters)
{
    e.ShowInfo("Hello World");
    e.Export("Hello World");
}

public interface IDocumentExporter
{
    string FormatName { get; }          
    void Export(string content);
    void ShowInfo(string content)
    {
        Console.WriteLine($"Экспорт в формат {FormatName}: {content}");
    }
}

public class TxtExporter : IDocumentExporter
{
    public string FormatName => "TXT";
    public void Export(string content)
    {
        Console.WriteLine("Создаём TXT документ");
    }
}                                        

public class PdfExporter : IDocumentExporter  
{
    public string FormatName => "PDF";
    public void Export(string content)
    {
        Console.WriteLine("Создаём PDF документ");
    }
}

public interface IReadable
{
    void Read(string filename);
}

public interface IWritable
{
    void Write(string filename, string content);
}

public interface ISavable
{
    void Save();
}

class TextDocument : IReadable, IWritable, ISavable
{
    private string content;

    public void Read(string filename)
    {
        Console.WriteLine($"Чтение из файла {filename}");
        content = "Текст из файла";
    }

    public void Write(string filename, string content)
    {
        Console.WriteLine($"Запись в файл {filename}: {content}");
        this.content = content;
    }

    public void Save()
    {
        Console.WriteLine($"Сохранено: {content}");
    }
}

interface IPlayable
{
    void Play();
}

class Guitar : IPlayable
{
    public void Play()               
    {
        Console.WriteLine("Гитара играет аккорды");
    }
}

class Piano : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Пианино играет мелодию");
    }
}

class Drum : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Барабан отбивает ритм");
    }
}