using Avalonia.Controls;
using Avalonia.Interactivity;

namespace salary;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        ResultText.Text = "Расчёт пока не реализован";
    }
}