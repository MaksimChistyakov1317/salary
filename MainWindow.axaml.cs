using System.Globalization;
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
        string lastName = LastName.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(lastName))
        {
            ResultText.Text = "Ошибка: введите фамилию.";
            return;
        }

        if (!double.TryParse(Hours.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double hours))
        {
            ResultText.Text = "Ошибка: введите корректное число часов.";
            return;
        }
        if (hours < 0)
        {
            ResultText.Text = "Ошибка: часы не могут быть отрицательными.";
            return;
        }

        if (!double.TryParse(Rate.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double rate))
        {
            ResultText.Text = "Ошибка: введите корректную ставку.";
            return;
        }
        if (rate <= 0)
        {
            ResultText.Text = "Ошибка: ставка должна быть больше нуля.";
            return;
        }

        double baseSalary = hours * rate;

        if (RbWithoutTax.IsChecked == true)
        {
            ResultText.Text = $"Сотрудник: {lastName}\nНачисленная зарплата: {baseSalary:F2} руб.";
        }
        else if (RbWithTax.IsChecked == true)
        {
            double net = baseSalary * 0.87;
            double tax = baseSalary * 0.13;
            string text = $"Сотрудник: {lastName}\nЗарплата за вычетом НДФЛ: {net:F2} руб.";
            if (ShowTaxCheck.IsChecked == true)
                text += $"\nСумма налога: {tax:F2} руб.";
            ResultText.Text = text;
        }
        else
        {
            double withBonus = baseSalary * 1.15;
            ResultText.Text = $"Сотрудник: {lastName}\nЗарплата с премией 15%: {withBonus:F2} руб.";
        }
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        LastName.Text = "";
        Hours.Text = "";
        Rate.Text = "";
        RbWithoutTax.IsChecked = true;
        ShowTaxCheck.IsChecked = false;
        ResultText.Text = "—";
    }

    private void ToggleToolbarItem_Click(object? sender, RoutedEventArgs e)
    {
        MainToolbar.IsVisible = !MainToolbar.IsVisible;
        ToggleToolbarItem.IsChecked = MainToolbar.IsVisible;
    }

    private void MenuItem_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
