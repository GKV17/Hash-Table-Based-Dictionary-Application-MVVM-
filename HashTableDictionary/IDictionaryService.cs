// IDictionaryService.cs
// Описание: Интерфейс сервиса словаря терминов.
//           Принципы SOLID: SRP (единственная зона ответственности),
//           DIP (зависимость от абстракции, а не от реализации).
namespace HashTableDictionary;

public interface IDictionaryService
{
    int Count { get; }

    bool Add(string term, string definition);

    bool Rename(string oldTerm, string newTerm);

    bool UpdateDefinition(string term, string newDefinition);

    bool Remove(string term);

    string? Find(string term);

    string[] GetAllTermsSorted();

    string GetStatistics();

    void Clear();
}
