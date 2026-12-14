using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WordTrainer;

public interface IProgressStore
{
    Progress Load();
    void Save(Progress data);
}

public sealed class JsonProgressStore(string path) : IProgressStore
{
    public Progress Load()
    {
        if (!File.Exists(path)) return Vocabulary.Initial();
        var data = JsonSerializer.Deserialize<Progress>(File.ReadAllText(path));
        if (!ProgressValidator.Valid(data))
            throw new InvalidDataException("Проверьте содержимое файла словаря.");
        return ProgressUpgrade.Apply(data!);
    }

    public void Save(Progress data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, path, true);
    }
}
