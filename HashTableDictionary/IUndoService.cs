// IUndoService.cs
// Автор: [Ваша фамилия]
// Описание: Интерфейс сервиса отмены последней операции.
namespace HashTableDictionary;

public interface IUndoService
{
    bool CanUndo { get; }

    void SaveState(string operationName, string term, string? definition);

    bool Undo();
}
