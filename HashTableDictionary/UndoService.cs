// UndoService.cs
// Описание: Модель — реализация отмены последней операции над словарём.
//           Хранит снимок состояния одной операции и восстанавливает его по запросу.

namespace HashTableDictionary;


public class UndoService : IUndoService
{

    private readonly IDictionaryService _dictionary;

    // Название сохранённой операции («Add», «Delete», «UpdateDefinition»).
    private string? _lastOperation;

    // Термин, к которому относится сохранённая операция.
    private string? _lastTerm;

    // Определение термина до выполнения операции.
    private string? _lastDefinition;

    /// <inheritdoc/>
    public bool CanUndo => _lastOperation != null;

    public UndoService(IDictionaryService dictionary)
    {
        _dictionary = dictionary;
    }

    // Реализация интерфейса 

    /// <inheritdoc/>
    public void SaveState(string operationName, string term, string? definition)
    {
        _lastOperation = operationName;
        _lastTerm = term;
        _lastDefinition = definition;
    }

    /// <inheritdoc/>
    public bool Undo()
    {
        if (!CanUndo || _lastTerm == null) return false;

        bool result = false;

        switch (_lastOperation)
        {
            case "Add":
                // Отмена добавления — удаляем только что добавленный термин.
                result = _dictionary.Remove(_lastTerm);
                break;

            case "Delete":
                // Отмена удаления — восстанавливаем термин с сохранённым определением.
                result = _dictionary.Add(_lastTerm, _lastDefinition ?? string.Empty);
                break;

            case "UpdateDefinition":
                // Отмена обновления определения — возвращаем прежнее значение.
                result = _dictionary.UpdateDefinition(_lastTerm, _lastDefinition ?? string.Empty);
                break;
        }

        // Сбрасываем сохранённое состояние — повторная отмена невозможна.
        _lastOperation = null;
        _lastTerm = null;
        _lastDefinition = null;

        return result;
    }
}
