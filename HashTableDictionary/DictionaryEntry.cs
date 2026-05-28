// DictionaryEntry.cs
// Описание: Модель — узел связного списка для разрешения коллизий хеш-таблицы методом цепочек.
namespace HashTableDictionary;


public class DictionaryEntry
{
    public string Term { get; }

    public string Definition { get; set; }

    public DictionaryEntry? Next { get; set; }

    public DictionaryEntry(string term, string definition)
    {
        Term = term;
        Definition = definition;
    }
}
