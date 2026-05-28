// App.xaml.cs
// Описание: Точка компоновки WPF-приложения.
//           Реализует двухоконный поток:
//             1. DictionarySelectionWindow — выбор словаря.
//             2. MainWindow               — редактирование выбранного словаря.
//           Закрытие MainWindow возвращает пользователя в окно выбора.

using System.Windows;
using HashTableDictionary;
using WPF.ViewModels;
using WPF.Views;

namespace WPF;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Не закрывать приложение при закрытии любого одного окна —
        // мы управляем жизненным циклом вручную.
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        RunSelectionLoop();
    }


    private void RunSelectionLoop()
    {
        while (true)
        {
            // Шаг 1: показываем окно выбора словаря
            var selectionVm  = new DictionarySelectionViewModel();
            var selectionWin = new DictionarySelectionWindow();
            selectionWin.BindViewModel(selectionVm);

            selectionWin.ShowDialog();   // ждём закрытия

            // Пользователь нажал «Отмена» или закрыл крестиком
            if (selectionVm.ChosenFilePath is null)
            {
                Shutdown();
                return;
            }

            // Шаг 2: показываем главное окно с выбранным словарём 
            IDictionaryService dictionaryService = new HashTableDictionaryService();
            IStorageService    storageService    = new JsonStorageService(dictionaryService);
            IUndoService       undoService       = new UndoService(dictionaryService);

            var mainVm  = new MainViewModel(dictionaryService, storageService,
                                            undoService, selectionVm.ChosenFilePath);
            var mainWin = new MainWindow();
            mainWin.BindViewModel(mainVm);

            mainWin.ShowDialog();        // ждём закрытия (кнопка «Назад» или крестик)

            // После закрытия MainWindow — возвращаемся к началу цикла
            // и снова показываем окно выбора.
        }
    }
}
