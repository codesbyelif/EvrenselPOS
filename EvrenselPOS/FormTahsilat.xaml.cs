using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EvrenselPOS
{
    public partial class FormTahsilat : Window
    {
        public decimal AnaToplam { get; set; }
        public decimal IndirimliToplam { get; set; }
        public bool IslemBasarili { get; set; } = false;

        public decimal NakitTutar { get; set; } = 0;
        public decimal KartTutar { get; set; } = 0;

        public FormTahsilat(decimal toplamTutar)
        {
            InitializeComponent();
            AnaToplam = toplamTutar;
            IndirimliToplam = toplamTutar;
            LblOdenecek.Text = $"{AnaToplam:N2} ₺";
            LblKalan.Text = $"{AnaToplam:N2} ₺";
        }

        private void Hesapla(object sender, RoutedEventArgs e)
        {
            if (LblOdenecek == null || LblIndirim == null || LblKalan == null || TxtIndirimMiktari == null)
            {
                return;
            }

            string girilenMetin = TxtIndirimMiktari.Text.Replace("%", "").Replace("₺", "").Trim();
            decimal indirim = 0;

            if (decimal.TryParse(girilenMetin, out decimal girilenIndirim))
            {
                if (RbYuzde.IsChecked == true)
                {
                    indirim = (AnaToplam * girilenIndirim) / 100m;
                }
                else
                {
                    indirim = girilenIndirim;
                }
            }

            IndirimliToplam = Math.Max(0, AnaToplam - indirim);
            LblIndirim.Text = $"{indirim:N2} ₺";

            string alinanMetin = TxtAlinanTutar.Text.Replace("₺", "").Trim();
            decimal alinan = 0;
            decimal.TryParse(alinanMetin, out alinan);

            decimal kalan = IndirimliToplam - alinan;

            if (kalan < 0)
            {
                LblKalan.Text = $"Para Üstü: {Math.Abs(kalan):N2} ₺";
            }
            else
            {
                LblKalan.Text = $"{kalan:N2} ₺";
            }
        }

        private void HizliPara_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string basilanDegerStr = btn.Content.ToString().Replace(" ₺", "").Trim();
                decimal.TryParse(basilanDegerStr, out decimal basilanDeger);

                string mevcutDegerStr = TxtAlinanTutar.Text.Replace("₺", "").Trim();
                decimal.TryParse(mevcutDegerStr, out decimal mevcutDeger);

                decimal yeniToplam = mevcutDeger + basilanDeger;
                TxtAlinanTutar.Text = yeniToplam.ToString("F2");
            }
        }

        private void HizliParaTamTutar_Click(object sender, RoutedEventArgs e)
        {
            TxtAlinanTutar.Text = IndirimliToplam.ToString("F2");
        }

        private void BtnNakitAl_Click(object sender, RoutedEventArgs e)
        {
            NakitTutar = IndirimliToplam;
            KartTutar = 0;
            IslemBasarili = true;
            MessageBox.Show("Nakit Tahsilat Başarıyla Alındı.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void BtnKartAl_Click(object sender, RoutedEventArgs e)
        {
            string alinanMetin = TxtAlinanTutar.Text.Replace("₺", "").Trim();
            decimal.TryParse(alinanMetin, out decimal alinanNakit);

            if (alinanNakit > 0 && alinanNakit < IndirimliToplam)
            {
                NakitTutar = alinanNakit;
                KartTutar = IndirimliToplam - alinanNakit;

                MessageBox.Show($"Parçalı Tahsilat Alındı:\n\n• Nakit Alınan: {NakitTutar:N2} ₺\n• Karttan Çekilecek: {KartTutar:N2} ₺\n\nİşlem Başarıyla Tamamlandı!", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                NakitTutar = 0;
                KartTutar = IndirimliToplam;

                MessageBox.Show("Kart Tahsilatı Başarıyla Alındı.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            IslemBasarili = true;
            this.Close();
        }

        private void BtnParcaliAl_Click(object sender, RoutedEventArgs e)
        {
            string alinanMetin = TxtAlinanTutar.Text.Replace("₺", "").Trim();
            decimal.TryParse(alinanMetin, out decimal alinanNakit);

            if (alinanNakit <= 0)
            {
                MessageBox.Show("Lütfen önce müşterinin verdiği Nakit tutarı giriniz!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (alinanNakit >= IndirimliToplam)
            {
                MessageBox.Show("Girilen Nakit tutar toplamdan fazla veya eşit! Normal NAKİT AL butonunu kullanabilirsiniz.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            decimal kalanKart = IndirimliToplam - alinanNakit;

            NakitTutar = alinanNakit;
            KartTutar = kalanKart;

            MessageBox.Show($"Parçalı Tahsilat Alındı:\n\n• Nakit Alınan: {alinanNakit:N2} ₺\n• Karttan Çekilecek: {kalanKart:N2} ₺\n\nİşlem Başarıyla Tamamlandı!", "Parçalı Ödeme Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);

            IslemBasarili = true;
            this.Close();
        }

        private void BtnBol_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtKisiSayisi.Text.Trim(), out int kisiSayisi) || kisiSayisi < 2)
            {
                MessageBox.Show("Lütfen 2 veya daha fazla kişi sayısı girin!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal kisiBasiTutar = Math.Round(IndirimliToplam / kisiSayisi, 2);
            decimal toplananNakit = 0;
            decimal toplananKart = 0;
            decimal kalanToplam = IndirimliToplam;

            for (int i = 1; i <= kisiSayisi; i++)
            {
                decimal buKisiTutari = (i == kisiSayisi) ? kalanToplam : kisiBasiTutar;

                string secim = KisiOdemeSec(i, kisiSayisi, buKisiTutari);

                if (secim == "IPTAL")
                {
                    MessageBox.Show("Bölüştürme işlemi iptal edildi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (secim == "Nakit")
                {
                    toplananNakit += buKisiTutari;
                }
                else
                {
                    toplananKart += buKisiTutari;
                }

                kalanToplam -= buKisiTutari;
            }

            NakitTutar = toplananNakit;
            KartTutar = toplananKart;
            IslemBasarili = true;

            MessageBox.Show($"Bölüştürülmüş Ödeme Tamamlandı:\n\n• Toplam Nakit: {toplananNakit:N2} ₺\n• Toplam Kart: {toplananKart:N2} ₺", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private string KisiOdemeSec(int kisiNo, int toplamKisi, decimal tutar)
        {
            string sonuc = "IPTAL";

            Window secimPenceresi = new Window
            {
                Title = $"{kisiNo}. Kişi Ödemesi",
                Width = 320,
                Height = 220,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(Color.FromRgb(0x1E, 0x1E, 0x1E))
            };

            StackPanel panel = new StackPanel { Margin = new Thickness(20) };

            panel.Children.Add(new TextBlock
            {
                Text = $"{kisiNo}. / {toplamKisi} Kişi",
                Foreground = Brushes.LightGray,
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 5)
            });

            panel.Children.Add(new TextBlock
            {
                Text = $"{tutar:N2} ₺",
                Foreground = Brushes.Yellow,
                FontSize = 26,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            });

            StackPanel butonlar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };

            Button btnNakit = new Button
            {
                Content = "NAKİT",
                Width = 110,
                Height = 42,
                Margin = new Thickness(5),
                Background = new SolidColorBrush(Color.FromRgb(0x5C, 0xB8, 0x5C)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };
            btnNakit.Click += (s, args) => { sonuc = "Nakit"; secimPenceresi.Close(); };

            Button btnKart = new Button
            {
                Content = "KART",
                Width = 110,
                Height = 42,
                Margin = new Thickness(5),
                Background = new SolidColorBrush(Color.FromRgb(0x02, 0x75, 0xD8)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };
            btnKart.Click += (s, args) => { sonuc = "Kart"; secimPenceresi.Close(); };

            butonlar.Children.Add(btnNakit);
            butonlar.Children.Add(btnKart);
            panel.Children.Add(butonlar);

            secimPenceresi.Content = panel;
            secimPenceresi.ShowDialog();

            return sonuc;
        }

        private void BtnKapat_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}