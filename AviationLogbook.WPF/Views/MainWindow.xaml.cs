using System.Windows;
using AviationLogbook.WPF.ViewModels;

namespace AviationLogbook.WPF.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = App.GetService<MainWindowViewModel>();
    }
}