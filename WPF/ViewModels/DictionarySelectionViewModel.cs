// DictionarySelectionViewModel.cs
// Описание: ViewModel первого окна — выбор, добавление и удаление словарей.

using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WPF.ViewModels;

public class DictionaryInfo
{
    public string DisplayName { get; set; } = string.Empty;
    public string FilePath    { get; set; } = string.Empty;
}

public partial class DictionarySelectionViewModel : ObservableObject
{
    // Список словарей 
    public ObservableCollection<DictionaryInfo> Dictionaries { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OpenCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteDictionaryCommand))]
    private DictionaryInfo? selectedDictionary;

    // Поле ввода имени нового словаря
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddDictionaryCommand))]
    private string newDictionaryName = string.Empty;

    // Сообщение статуса
    [ObservableProperty]
    private string statusMessage = string.Empty;

    // ── Результат выбора
    public string? ChosenFilePath { get; private set; }

    // Событие закрытия окна
    public event Action? CloseRequested;

    // Хранилище конфигурации словарей 
    private static readonly string BaseDir     = AppDomain.CurrentDomain.BaseDirectory;
    private static readonly string ConfigFile  = Path.Combine(BaseDir, "dictionaries.cfg");

   
    public DictionarySelectionViewModel()
    {
        LoadAvailableDictionaries();
    }

    // Команды 

    [RelayCommand(CanExecute = nameof(CanOpen))]
    private void Open()
    {
        ChosenFilePath = SelectedDictionary!.FilePath;
        CloseRequested?.Invoke();
    }
    private bool CanOpen() => SelectedDictionary is not null;

    [RelayCommand]
    private void Cancel()
    {
        ChosenFilePath = null;
        CloseRequested?.Invoke();
    }

    //Добавляет новый словарь с именем из поля ввода.

    [RelayCommand(CanExecute = nameof(CanAddDictionary))]
    private void AddDictionary()
    {
        string name = NewDictionaryName.Trim();

        // Проверяем на дубликат имени
        if (Dictionaries.Any(d => d.DisplayName.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            StatusMessage = $"⚠ Словарь «{name}» уже существует.";
            return;
        }

        // Генерируем безопасное имя файла
        string safeFile = MakeSafeFileName(name) + ".json";
        string filePath = Path.Combine(BaseDir, safeFile);

        // Убедимся в уникальности имени файла
        int counter = 1;
        while (File.Exists(filePath) ||
               Dictionaries.Any(d => d.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase)))
        {
            safeFile = MakeSafeFileName(name) + $"_{counter++}.json";
            filePath = Path.Combine(BaseDir, safeFile);
        }

        var info = new DictionaryInfo { DisplayName = name, FilePath = filePath };
        Dictionaries.Add(info);
        SelectedDictionary  = info;
        NewDictionaryName   = string.Empty;
        StatusMessage       = $"✔ Словарь «{name}» добавлен. Откройте его чтобы начать.";

        SaveConfig();
    }
    private bool CanAddDictionary() => !string.IsNullOrWhiteSpace(NewDictionaryName);

    //Удаляет выбранный словарь из списка (и файл, если он существует)
    [RelayCommand(CanExecute = nameof(CanDeleteDictionary))]
    private void DeleteDictionary()
    {
        var target = SelectedDictionary!;

        // Удаляем файл словаря, если он уже создан
        if (File.Exists(target.FilePath))
        {
            try   { File.Delete(target.FilePath); }
            catch { StatusMessage = $"⚠ Не удалось удалить файл: {target.FilePath}"; return; }
        }

        int idx = Dictionaries.IndexOf(target);
        Dictionaries.Remove(target);

        // Выбираем соседний элемент
        SelectedDictionary = Dictionaries.Count > 0
            ? Dictionaries[Math.Max(0, idx - 1)]
            : null;

        StatusMessage = $"✔ Словарь «{target.DisplayName}» удалён.";
        SaveConfig();
    }
    private bool CanDeleteDictionary() => SelectedDictionary is not null;

    // Сохранение / загрузка конфигурации 

    // Сохраняет список словарей в текстовый файл: каждая строка = "DisplayName|FilePath".

    private void SaveConfig()
    {
        try
        {
            var lines = Dictionaries.Select(d => $"{d.DisplayName}|{d.FilePath}");
            File.WriteAllLines(ConfigFile, lines, System.Text.Encoding.UTF8);
        }
        catch {  }
    }


    // Загружает список словарей. Если конфиг-файл есть — читает его.
    // Иначе создаёт 4 стандартных записи и сохраняет конфиг.
    private void LoadAvailableDictionaries()
    {
        if (File.Exists(ConfigFile))
        {
            foreach (string line in File.ReadAllLines(ConfigFile, System.Text.Encoding.UTF8))
            {
                var parts = line.Split('|', 2);
                if (parts.Length == 2)
                {
                    Dictionaries.Add(new DictionaryInfo
                    {
                        DisplayName = parts[0],
                        FilePath    = parts[1]
                    });
                }
            }
        }
        else
        {
            // Первый запуск — 4 предопределённых словаря
            var predefined = new[]
            {
                ("Искусственный интеллект", "ai_dictionary.json"),
                ("Базы данных",             "db_dictionary.json"),
                ("Язык C#",                 "csharp_dictionary.json"),
                ("Общий словарь",           "dictionnaire.json"),
            };

            foreach (var (name, file) in predefined)
            {
                Dictionaries.Add(new DictionaryInfo
                {
                    DisplayName = name,
                    FilePath    = Path.Combine(BaseDir, file)
                });
            }

            SaveConfig();
        }

        SelectedDictionary = Dictionaries.FirstOrDefault();
    }

    // Вспомогательное 

    private static string MakeSafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe    = new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        return safe.Replace(' ', '_').ToLowerInvariant();
    }
}
