using System.Windows;

namespace Lpk5aWpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnSapa_Click(object sender, RoutedEventArgs e)
    {
        string nama = TxtNama.Text.Trim();

        if (string.IsNullOrEmpty(nama))
        {
            LblHasil.Text = "Nama tidak boleh kosong!";
        }
        else
        {
            LblHasil.Text = $"Halo, {nama}! Selamat datang di C# WPF.";
        }
    }
}