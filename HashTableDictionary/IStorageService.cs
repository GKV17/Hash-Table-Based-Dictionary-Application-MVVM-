// IStorageService.cs
// Описание: Интерфейс сервиса сохранения и загрузки словаря.
//           Принцип OCP: новые форматы (XML, CSV…) добавляются
//           отдельными реализациями без изменения существующего кода.
namespace HashTableDictionary;

public interface IStorageService
{
    bool Save(string filePath);

    int Load(string filePath);
}
