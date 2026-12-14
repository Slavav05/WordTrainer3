using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WordTrainer;

// Снимки строятся из тех же окон и обработчиков, что используются при обычном запуске.
internal static class ReportImages
{
    private sealed class DemoStore : IProgressStore
    {
        private Progress data = Vocabulary.Initial();
        public Progress Load() => data;
        public void Save(Progress updated) => data = updated;
    }

    internal static void Create(string directory)
    {
        Directory.CreateDirectory(directory);
        var store = new DemoStore();
        var window = new MainWindow(store);
        window.Show();
        Capture(window.Page, directory, "image1.png");
        var wrong = window.Answers.Children.OfType<Button>().First(b => (string)b.Tag != "лиса");
        wrong.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Capture(window.Page, directory, "image2.png");
        var form = new AddWindow(store.Load().Words, "Животные") { Owner = window };
        form.Show();
        form.English.Text = "wolf";
        form.Russian.Text = "волк";
        Capture(form.Form, directory, "image3.png");
        form.Close();
        window.Close();
    }

    private static void Capture(FrameworkElement element, string directory, string name)
    {
        element.UpdateLayout();
        var bitmap = new RenderTargetBitmap((int)System.Math.Ceiling(element.ActualWidth),
            (int)System.Math.Ceiling(element.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(element);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var output = File.Create(Path.Combine(directory, name));
        encoder.Save(output);
    }
}
