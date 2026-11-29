using System.Windows;
using PhotoSequence.App.ViewModels;

namespace PhotoSequence.App;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}