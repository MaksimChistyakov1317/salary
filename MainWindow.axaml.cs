using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace salary;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private string _resultText = "—";

    public string ResultText
    {
        get => _resultText;
        set
        {
            if (_resultText == value) return;
            _resultText = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;  
        LoadSettings();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        string lastName = LastNameBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(lastName))
        {
            ResultText = "Ошибка: введите фамилию.";
            return;
        }

        if (!double.TryParse(HoursBox.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double hours))
        {
            ResultText = "Ошибка: введите корректное число часов.";
            return;
        }
        if (hours < 0)
        {
            ResultText = "Ошибка: часы не могут быть отрицательными.";
            return;
        }

        if (!double.TryParse(RateBox.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double rate))
        {
            ResultText = "Ошибка: введите корректную ставку.";
            return;
        }
        if (rate <= 0)
        {
            ResultText = "Ошибка: ставка должна быть больше нуля.";
            return;
        }

        double baseSalary = hours * rate;

        if (RbWithoutTax.IsChecked == true)
        {
            ResultText = $"Сотрудник: {lastName}\nНачисленная зарплата: {baseSalary:F2} руб.";
        }
        else if (RbWithTax.IsChecked == true)
        {
            double net = baseSalary * 0.87;
            double tax = baseSalary * 0.13;
            string text = $"Сотрудник: {lastName}\nЗарплата за вычетом НДФЛ: {net:F2} руб.";
            if (ShowTaxCheckBox.IsChecked == true)
                text += $"\nСумма налога: {tax:F2} руб.";
            ResultText = text;
        }
        else
        {
            double withBonus = baseSalary * 1.15;
            ResultText = $"Сотрудник: {lastName}\nЗарплата с премией 15%: {withBonus:F2} руб.";
        }
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        LastNameBox.Text = "";
        HoursBox.Text = "";
        RateBox.Text = "";
        RbWithoutTax.IsChecked = true;
        ShowTaxCheckBox.IsChecked = false;
        ResultText = "—";
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ToggleToolbar_Click(object? sender, RoutedEventArgs e)
    {
        MainToolbar.IsVisible = !MainToolbar.IsVisible;
        ToggleToolbarItem.IsChecked = MainToolbar.IsVisible;
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var win = new SettingsWindow();
        win.WidthValue = (int)this.Width;
        await win.ShowDialog(this);

        if (win.IsApplied)
        {
            this.Width = win.WidthValue;
            this.Background = win.SelectedColor == "Серый" ? Brushes.LightGray :
                              win.SelectedColor == "Голубой" ? Brushes.LightBlue : Brushes.DarkOrange;
            SaveSettings();
        }
    }
    private void LoadSettings()
    {
        if (!File.Exists("settings.txt")) return;
        try
        {
            string[] lines = File.ReadAllLines("settings.txt");
            if (lines.Length >= 1 && int.TryParse(lines[0], out int w) && w > 400)
                this.Width = w;
            if (lines.Length >= 2)
            {
                if (lines[1] == "Серый") this.Background = Brushes.LightGray;
                else if (lines[1] == "Голубой") this.Background = Brushes.LightBlue;
                else if (lines[1] == "Оранжевый") this.Background = Brushes.DarkOrange;

                
            }
        }
        catch { }
    }

    private void SaveSettings()
    {
        try
        {
            string color = "Оранжевый";
            if (this.Background == Brushes.LightGray) color = "Серый";
            else if (this.Background == Brushes.LightBlue) color = "Голубой";

            File.WriteAllLines("settings.txt", new[] { ((int)this.Width).ToString(), color });
        }
        catch { }
    }
}