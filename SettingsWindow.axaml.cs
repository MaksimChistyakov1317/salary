using Avalonia.Controls;
using Avalonia.Interactivity;

namespace salary;

public partial class SettingsWindow : Window
{
    public int WidthValue { get; set; } = 680;
    public string SelectedColor { get; set; } = "Оранжевый";
    public bool IsApplied { get; private set; }

    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (RbGray.IsChecked == true) SelectedColor = "Серый";
        else if (RbBlue.IsChecked == true) SelectedColor = "Голубой";
        else SelectedColor = "Оранжевый";

        if (Rb600.IsChecked == true) WidthValue = 600;
        else if (Rb800.IsChecked == true) WidthValue = 800;
        else WidthValue = 680;

        IsApplied = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        IsApplied = false;
        Close();
    }
}