using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;

namespace Lam6_izvp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        comboBoxThemes.SelectedIndex = 0;
    }

    private void OnNextClick(object? sender, RoutedEventArgs e)
    {
        MainTabControl.SelectedIndex++;
    }

    private void OnCheckChanged(object? sender, RoutedEventArgs e)
    {
        // Dynamic logic: change background to simulate PictureBox behavior
        if (cbShowImage.IsChecked == true)
        {
            ImgPlaceholder.Background = Brushes.LightBlue;
        }
        else
        {
            ImgPlaceholder.Background = Brushes.Transparent;
        }

        // Analysis of Indeterminate state (3rd state)
        if (cbThreeState.IsChecked == null)
        {
            lblResult.Text = "Warning: Indeterminate state detected!";
        }
    }

    private void OnShowResult(object? sender, RoutedEventArgs e)
    {
        string difficulty = rbEasy.IsChecked == true ? "Easy" : (rbMedium.IsChecked == true ? "Medium" : "Hard");
        
        string theme = "Not selected";
        if (comboBoxThemes.SelectedItem is ComboBoxItem item)
        {
            theme = item.Content?.ToString() ?? "Not selected";
        }
        
        string features = "";
        if (cbShowImage.IsChecked == true) features += "Image enabled, ";
        if (cbOption2.IsChecked == true) features += "Option 2 active, ";
        
        string threeStateText = cbThreeState.IsChecked switch
        {
            true => "Checked",
            false => "Unchecked",
            _ => "Indeterminate"
        };
        features += $"Importance: {threeStateText}";

        string summary = $"--- SUMMARY ---\n" +
                         $"Difficulty: {difficulty}\n" +
                         $"Theme: {theme}\n" +
                         $"Settings: {features}";

        lblResult.Text = summary;
    }
}
