using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace EvrenselPOS
{
    public partial class FormUrunEkle : Window
    {
        public UrunModel? YeniUrun { get; set; }

        public FormUrunEkle(List<string> kategoriler)
        {
            InitializeComponent();
            CmbKategori.ItemsSource = kategoriler;
            CmbKategori.SelectedIndex = 0;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            TxtBarkod.Focus();
        }

        private void TxtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TxtUrunAdi.Focus();
                TxtUrunAdi.SelectAll();
            }
        }

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtUrunAdi.Text) || string.IsNullOrWhiteSpace(TxtFiyat.Text))
            {
                MessageBox.Show("Lütfen ürün adı ve fiyat alanlarını doldurun!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (decimal.TryParse(TxtFiyat.Text, out decimal fiyat))
            {
                YeniUrun = new UrunModel
                {
                    Barkod = TxtBarkod.Text.Trim(),
                    UrunAdi = TxtUrunAdi.Text.ToUpper(),
                    Fiyat = fiyat,
                    Kategori = CmbKategori.SelectedItem.ToString() ?? "DİĞER"
                };
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Geçersiz fiyat formatı!", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnIptal_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}