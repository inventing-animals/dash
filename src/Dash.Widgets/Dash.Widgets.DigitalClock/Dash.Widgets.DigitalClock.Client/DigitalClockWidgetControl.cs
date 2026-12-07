using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;

namespace Dash.Widgets.DigitalClock.Client;

public class DigitalClockWidgetControl : UserControl
{
    private readonly TextBlock? _timeTextBlock;
    private readonly DispatcherTimer _timer;

    public DigitalClockWidgetControl()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };
        _timer.Tick += TimerTick;

        _timeTextBlock = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        Content = _timeTextBlock;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _timer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        var now = DateTime.Now;
        var timeString = now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        _timeTextBlock!.Text = timeString;
    }
}