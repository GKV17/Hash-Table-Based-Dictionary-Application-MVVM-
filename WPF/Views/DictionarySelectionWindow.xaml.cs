// DictionarySelectionWindow.xaml.cs
// Описание: Code-behind первого окна.
//           Единственная логика — подписка на CloseRequested и двойной клик.

using System.Windows;
using System.Windows.Input;
using WPF.ViewModels;

namespace WPF.Views;

public partial class DictionarySelectionWindow : Window
{
    public DictionarySelectionWindow()
    {
        InitializeComponent();
    }


    public void BindViewModel(DictionarySelectionViewModel vm)
    {
        DataContext = vm;
        vm.CloseRequested += () => Close();
    }

    private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is DictionarySelectionViewModel vm &&
            vm.OpenCommand.CanExecute(null))
        {
            vm.OpenCommand.Execute(null);
        }
    }
}
