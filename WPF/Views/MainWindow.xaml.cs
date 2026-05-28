// MainWindow.xaml.cs
// Описание: Code-behind главного окна.
//           Единственная логика — подписка на BackRequested.

using System.Windows;
using WPF.ViewModels;

namespace WPF.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }


    public void BindViewModel(MainViewModel vm)
    {
        DataContext       = vm;
        vm.BackRequested += () => Close();
    }
}
