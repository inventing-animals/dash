using Avalonia.Controls;
using Dash.Client.ViewModels;

namespace Dash.Client.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var mainWindowModel = new MainViewModel();

        DataContext = mainWindowModel;
    }
}