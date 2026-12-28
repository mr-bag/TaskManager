using Avalonia.Controls;
using TaskManager.Desktop.ViewModels;

namespace TaskManager.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        Opened += async (_, _) =>
        {
            if (DataContext is MainViewModel vm)
            {
                await vm.RefreshCommand.ExecuteAsync(null);
            }

            TitleInput.Focus();
        };
    }
}
