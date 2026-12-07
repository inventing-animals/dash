using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media.Imaging;

namespace Dash.Widgets.Picture.Client;

public class PictureWidgetControl : UserControl
{
    private readonly Image _image;
    private readonly string _source = @"";

    public PictureWidgetControl(PictureWidgetSettings settings)
    {
        _image = new Image
        {
            Source = new Bitmap(settings.PictureUrl),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        Content = _image;
    }

    public void SetSource(string source)
    {
        _image.Source = new Bitmap(source);
    }
    
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
    }
}