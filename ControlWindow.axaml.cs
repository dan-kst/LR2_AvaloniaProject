using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;

namespace LR2_AvaloniaProject;

public partial class ControlWindow : Window
{
  public ControlWindow()
  {
    InitializeComponent();
  }

  // Helper to get the main window safely
  private MainWindow? GetMainApp()
  {
    return Owner as MainWindow;
  }

  private void SizeSlider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
  {
    var main = GetMainApp();
    if (main != null)
    {
      // Update width and height of the rectangle
      main.Bouncer.Width = e.NewValue;
      main.Bouncer.Height = e.NewValue;
    }
  }

  private void SpeedSlider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
  {
    var main = GetMainApp();
    if (main != null)
    {
      // Update Timer Interval
      main.AnimationTimer.Interval = TimeSpan.FromMilliseconds(e.NewValue);
    }
  }

  private void Color_Checked(object? sender, RoutedEventArgs e)
  {
    var main = GetMainApp();
    if (main == null) return;

    if (sender is RadioButton rb && rb.IsChecked == true)
    {
      switch (rb.Name)
      {
        case "RadioBlue":
          main.Bouncer.Fill = Brushes.Blue;
          break;
        case "RadioRed":
          main.Bouncer.Fill = Brushes.Red;
          break;
        case "RadioGreen":
          main.Bouncer.Fill = Brushes.Green;
          break;
      }
    }
  }

  private void OpenChart_Click(object? sender, RoutedEventArgs e)
  {
    var chartWin = new ChartWindow();
    chartWin.Show(this);
  }

  private void Close_Click(object? sender, RoutedEventArgs e)
  {
    GetMainApp()?.Close();
  }
}