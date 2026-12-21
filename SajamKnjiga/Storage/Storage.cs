using SajamKnjiga.Serialization;

namespace SajamKnjiga.Storage;

public class Storage<T> where T : ISerializable, new()
{
    private readonly string _fileName;
    private readonly Serializer<T> _serializer = new();

    public Storage(string fileName)
    {
        // Putanja kreće iz bin foldera projekta koji je pokrenut (SajamKnjiga ili GUI),
        // pa se vraća do foldera solution-a i odatle ide u SajamKnjiga/Data.
        // Po uzoru na Storage klasu sa vežbi 8 (ValidationExample).
        char separator = Path.DirectorySeparatorChar;
        _fileName = $"..{separator}..{separator}..{separator}..{separator}SajamKnjiga{separator}Data{separator}{fileName}";
    }

    public List<T> Load()
    {
        if (!File.Exists(_fileName))
        {
            FileStream fs = File.Create(_fileName);
            fs.Close();
        }

        IEnumerable<string> lines = File.ReadLines(_fileName);
        List<T> objects = _serializer.FromCSV(lines);

        return objects;
    }

    public void Save(List<T> objects)
    {
        string serializedObjects = _serializer.ToCSV(objects);

        using (StreamWriter streamWriter = new StreamWriter(_fileName))
        {
            streamWriter.Write(serializedObjects);
        }
    }
}
