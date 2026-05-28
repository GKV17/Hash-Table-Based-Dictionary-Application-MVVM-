// MainViewModel.cs
// Описание: ViewModel главного окна словаря.
//           Принимает путь к файлу словаря при создании и загружает его.
//           Добавлена команда «Назад» для возврата в окно выбора словаря.

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HashTableDictionary;
using WPF.Models;

namespace WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // Путь к файлу словаря 
    private readonly string _saveFilePath;

    // Внедрённые сервисы (Model) 
    private readonly IDictionaryService _dictionary;
    private readonly IStorageService    _storage;
    private readonly IUndoService       _undo;


    // Событие: вернуться в окно выбора
    public event Action? BackRequested;

    // Наблюдаемые свойства 

    public ObservableCollection<TermItem> Terms { get; } = new();

    [ObservableProperty]
    private TermItem? selectedTermItem;

    [ObservableProperty]
    private string selectedTermForEdit = string.Empty;

    [ObservableProperty]
    private string newTermName = string.Empty;

    [ObservableProperty]
    private string newDefinition = string.Empty;

    [ObservableProperty]
    private string statusMessage = "Готово.";

    // Имя открытого словаря — показывается в заголовке окна.
    [ObservableProperty]
    private string dictionaryTitle = string.Empty;



    public MainViewModel(IDictionaryService dictionary,
                         IStorageService    storage,
                         IUndoService       undo,
                         string             filePath)
    {
        _dictionary   = dictionary;
        _storage      = storage;
        _undo         = undo;
        _saveFilePath = filePath;

        DictionaryTitle = System.IO.Path.GetFileNameWithoutExtension(filePath);

        // Загружаем файл, если он уже существует
        int loaded = _storage.Load(_saveFilePath);
        StatusMessage = loaded >= 0
            ? $"Загружено {loaded} терминов."
            : "Новый словарь — файл будет создан при сохранении.";

        RefreshTermList();
    }

    // Обработчики изменения свойств

    partial void OnSelectedTermItemChanged(TermItem? value)
    {
        if (value is null)
        {
            SelectedTermForEdit = string.Empty;
            NewTermName         = string.Empty;
            NewDefinition       = string.Empty;
            return;
        }

        SelectedTermForEdit = value.Term;
        NewTermName         = value.Term;
        NewDefinition       = value.Definition;
    }

    // ── Команды ──────────────────────────────────────────────────────────

    // Закрывает словарь и возвращает в окно выбора.
    [RelayCommand]
    private void GoBack()
    {
        BackRequested?.Invoke();
    }

    [RelayCommand]
    private void AddTerm()
    {
        if (string.IsNullOrWhiteSpace(NewTermName)) return;

        if (_dictionary.Add(NewTermName, NewDefinition))
        {
            _undo.SaveState("Add", NewTermName, NewDefinition);
            StatusMessage = $"Термин «{NewTermName}» добавлен.";
            NewTermName   = string.Empty;
            NewDefinition = string.Empty;
            SelectedTermItem = null;
            RefreshTermList();
        }
        else
        {
            StatusMessage = "Такой термин уже существует.";
        }
    }

    [RelayCommand]
    private void UpdateDefinition()
    {
        if (string.IsNullOrWhiteSpace(SelectedTermForEdit)) return;

        string? oldDefinition = _dictionary.Find(SelectedTermForEdit);

        if (_dictionary.UpdateDefinition(SelectedTermForEdit, NewDefinition))
        {
            _undo.SaveState("UpdateDefinition", SelectedTermForEdit, oldDefinition);
            StatusMessage = "✔ Определение обновлено.";
            RefreshTermList();
        }
        else
        {
            StatusMessage = "Термин не найден.";
        }
    }

    [RelayCommand]
    private void RenameTerm()
    {
        if (string.IsNullOrWhiteSpace(SelectedTermForEdit) ||
            string.IsNullOrWhiteSpace(NewTermName)) return;

        if (string.Equals(SelectedTermForEdit, NewTermName, StringComparison.OrdinalIgnoreCase))
        {
            StatusMessage = "Имя не изменилось.";
            return;
        }

        if (_dictionary.Rename(SelectedTermForEdit, NewTermName))
        {
            StatusMessage       = $"«{SelectedTermForEdit}» → «{NewTermName}».";
            SelectedTermForEdit = NewTermName;
            RefreshTermList();
        }
        else
        {
            StatusMessage = "Не удалось переименовать: термин с таким именем уже существует.";
        }
    }

    [RelayCommand]
    private void DeleteTerm()
    {
        if (string.IsNullOrWhiteSpace(SelectedTermForEdit)) return;

        string? oldDefinition = _dictionary.Find(SelectedTermForEdit);

        if (_dictionary.Remove(SelectedTermForEdit))
        {
            _undo.SaveState("Delete", SelectedTermForEdit, oldDefinition);
            StatusMessage    = $"Термин «{SelectedTermForEdit}» удалён.";
            SelectedTermItem = null;
            NewTermName      = string.Empty;
            NewDefinition    = string.Empty;
            RefreshTermList();
        }
        else
        {
            StatusMessage = "Термин не найден.";
        }
    }

    [RelayCommand]
    private void Save()
    {
        StatusMessage = _storage.Save(_saveFilePath)
            ? $"Сохранено: {_saveFilePath}"
            : "Ошибка сохранения.";
    }

    [RelayCommand]
    private void Load()
    {
        int count = _storage.Load(_saveFilePath);

        if (count >= 0)
        {
            StatusMessage    = $"Загружено {count} терминов из файла.";
            SelectedTermItem = null;
            NewTermName      = string.Empty;
            NewDefinition    = string.Empty;
            RefreshTermList();
        }
        else
        {
            StatusMessage = $"Файл не найден или повреждён: {_saveFilePath}";
        }
    }

    [RelayCommand]
    private void Undo()
    {
        if (!_undo.CanUndo)
        {
            StatusMessage = "Нечего отменять.";
            return;
        }

        if (_undo.Undo())
        {
            StatusMessage    = "Операция отменена.";
            SelectedTermItem = null;
            NewTermName      = string.Empty;
            NewDefinition    = string.Empty;
            RefreshTermList();
        }
        else
        {
            StatusMessage = "Не удалось отменить операцию.";
        }
    }

    // Вспомогательные методы 

    private void RefreshTermList()
    {
        Terms.Clear();

        foreach (string term in _dictionary.GetAllTermsSorted())
        {
            Terms.Add(new TermItem
            {
                Term       = term,
                Definition = _dictionary.Find(term) ?? string.Empty
            });
        }
    }
}
