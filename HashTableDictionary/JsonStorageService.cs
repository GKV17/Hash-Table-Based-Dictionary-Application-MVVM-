// JsonStorageService.cs
// Описание: Модель — реализация сервиса сохранения и загрузки словаря в формате JSON.
using System.Text;
using System.Text.Json;

namespace HashTableDictionary;

public class JsonStorageService : IStorageService
{
    private readonly IDictionaryService _dictionary;

    //cоздаёт сервис хранения, связанный с указанным словарём.
    public JsonStorageService(IDictionaryService dictionary)
    {
        _dictionary = dictionary;
    }

    //Реализация интерфейса

    /// <inheritdoc/>
    public bool Save(string filePath)
    {
        try
        {
            var data = new SerializableDictionary();
            string[] terms = _dictionary.GetAllTermsSorted();

            foreach (string term in terms)
            {
                string? definition = _dictionary.Find(term);

                if (definition != null)
                {
                    data.Entries.Add(new TermDefinitionPair
                    {
                        Term = term,
                        Definition = definition
                    });
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json, Encoding.UTF8);

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <inheritdoc/>
    public int Load(string filePath)
    {
        try
        {
            if (!File.Exists(filePath)) return -1;

            string json = File.ReadAllText(filePath, Encoding.UTF8);
            var data = JsonSerializer.Deserialize<SerializableDictionary>(json);

            if (data?.Entries == null) return -1;

            _dictionary.Clear();
            int count = 0;

            foreach (var pair in data.Entries)
            {
                if (_dictionary.Add(pair.Term, pair.Definition))
                {
                    count++;
                }
            }

            return count;
        }
        catch
        {
            return -1;
        }
    }
}
