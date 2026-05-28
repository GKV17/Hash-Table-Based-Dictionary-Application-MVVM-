// SerializableDictionary.cs
// Описание: Модель данных для сериализации содержимого словаря в формат JSON.

using System.Text.Json.Serialization;

namespace HashTableDictionary;

public class SerializableDictionary
{
    // Список пар «термин — определение».
    [JsonPropertyName("entries")]
    public List<TermDefinitionPair> Entries { get; set; } = new();

    // Версия формата файла.
    [JsonPropertyName("version")]
    public int Version { get; set; } = 1;

    //Дата и время сохранения файла.
    [JsonPropertyName("saveDate")]
    public string SaveDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
}

public class TermDefinitionPair
{
    // Термин.
    [JsonPropertyName("term")]
    public string Term { get; set; } = string.Empty;

    // Определение термина
    [JsonPropertyName("definition")]
    public string Definition { get; set; } = string.Empty;
}
