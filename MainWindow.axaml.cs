using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;

namespace LR2_AvaloniaProject;

public partial class MainWindow : Window
{
  // Speed vectors
  public double SpeedX { get; set; } = 2.0;
  public double SpeedY { get; set; } = 2.0;

  public DispatcherTimer AnimationTimer { get; set; }

  public MainWindow()
  {
    InitializeComponent();

    // Setup Timer
    AnimationTimer = new DispatcherTimer();
    AnimationTimer.Tick += Timer_Tick;
    AnimationTimer.Interval = TimeSpan.FromMilliseconds(20);

    // Launch Control Window immediately upon loading
    Opened += (s, e) =>
    {
      AnimationTimer.Start();
      var form2 = new ControlWindow();
      form2.Show(this);
    };
  }

  private void Timer_Tick(object? sender, EventArgs e)
  {
    // Get current position
    double currentLeft = Canvas.GetLeft(Bouncer);
    double currentTop = Canvas.GetTop(Bouncer);
    double canvasWidth = MainCanvas.Bounds.Width;
    double canvasHeight = MainCanvas.Bounds.Height;

    // Collision Logic
    if (currentTop <= 0 || currentTop >= (canvasHeight - Bouncer.Height))
    {
      SpeedX = -SpeedX;
    }

    if (currentLeft <= 0 || currentLeft >= (canvasWidth - Bouncer.Width))
    {
      SpeedY = -SpeedY;
    }

    // Apply movement
    Canvas.SetTop(Bouncer, currentTop + SpeedX);
    Canvas.SetLeft(Bouncer, currentLeft + SpeedY);
  }
}