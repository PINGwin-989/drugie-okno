using Avalonia.Controls;
using Avalonia.Media;

namespace okno;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        PokazButton.Click += (_, _) =>
        {
            var tekst = string.IsNullOrWhiteSpace(WiadomoscInput.Text) ? "Brak tekstu" : WiadomoscInput.Text;
            WynikText.Text = tekst;
            WynikText.FontSize = RozmiarSuwak.Value;
            var wyrozniony = WyroznijCheck.IsChecked == true;
            WynikText.FontWeight = wyrozniony ? FontWeight.Bold : FontWeight.Normal;
            WynikText.Foreground = wyrozniony ? Brushes.DarkOrange : Brushes.Black;
        };
    }
}