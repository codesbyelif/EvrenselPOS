using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace EvrenselPOS
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<SepetElemani> Sepet { get; set; } = new ObservableCollection<SepetElemani>();
        private decimal genelToplam = 0;

        public static decimal GunlukNakitToplam = 0;
        public static decimal GunlukKartToplam = 0;
        public static decimal GunlukVeresiyeToplam = 0;
        public static decimal GunlukIndirimToplam = 0;

        public static List<VeresiyeMusteri> VeresiyeListesi = new List<VeresiyeMusteri>();

        private List<UrunModel> tumUrunler = new List<UrunModel>();
        private string aktifKategori = "TÜMÜ";

        public MainWindow()
        {
            InitializeComponent();
            DgSepet.ItemsSource = Sepet;
            VerileriVeKategorileriHazirla();
        }

        private void VerileriVeKategorileriHazirla()
        {
            tumUrunler = new List<UrunModel>
            {
                new UrunModel { Barkod = "869001", UrunAdi = "OVERSIZE T-SHIRT (S)", Fiyat = 350.00m, Kategori = "ÜST GİYİM" },
                new UrunModel { Barkod = "869002", UrunAdi = "KAPÜŞONLU SWEATSHIRT (M)", Fiyat = 650.00m, Kategori = "ÜST GİYİM" },
                new UrunModel { Barkod = "869003", UrunAdi = "BASİC V-YAKA T-SHIRT (L)", Fiyat = 290.00m, Kategori = "ÜST GİYİM" },

                new UrunModel { Barkod = "869004", UrunAdi = "SLIM FIT KOT PANTOLON (32)", Fiyat = 850.00m, Kategori = "ALT GİYİM" },
                new UrunModel { Barkod = "869005", UrunAdi = "KETEN PANTOLON (34)", Fiyat = 750.00m, Kategori = "ALT GİYİM" },
                new UrunModel { Barkod = "869006", UrunAdi = "KARGO PANTOLON (32)", Fiyat = 900.00m, Kategori = "ALT GİYİM" },

                new UrunModel { Barkod = "869007", UrunAdi = "DERİ MONT (L)", Fiyat = 2250.00m, Kategori = "DIŞ GİYİM" },
                new UrunModel { Barkod = "869008", UrunAdi = "ŞİŞME MONT (XL)", Fiyat = 1750.00m, Kategori = "DIŞ GİYİM" },

                new UrunModel { Barkod = "869009", UrunAdi = "DERİ KEMER", Fiyat = 250.00m, Kategori = "AKSESUAR" },
                new UrunModel { Barkod = "869010", UrunAdi = "SPOR ÇORAP 3LÜ PAKET", Fiyat = 120.00m, Kategori = "AKSESUAR" }
            };

            KategoriButonlariniOlustur();
            UrunleriYukle("TÜMÜ");
        }

        private void KategoriButonlariniOlustur()
        {
            string[] kategoriler = { "TÜMÜ", "ÜST GİYİM", "ALT GİYİM", "DIŞ GİYİM", "AKSESUAR" };
            PnlKategoriler.Children.Clear();

            foreach (var kat in kategoriler)
            {
                Button btnKat = new Button
                {
                    Content = kat,
                    Height = 45,
                    Padding = new Thickness(15, 5, 15, 5),
                    Margin = new Thickness(1),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2B579A")),
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold,
                    Tag = kat
                };
                btnKat.Click += KategoriButon_Click;
                PnlKategoriler.Children.Add(btnKat);
            }

            Button btnVeresiye = new Button
            {
                Content = "VERESİYE",
                Height = 45,
                Padding = new Thickness(12, 5, 12, 5),
                Margin = new Thickness(5, 1, 1, 1),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0AD4E")),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };
            btnVeresiye.Click += BtnVeresiye_Click;
            PnlKategoriler.Children.Add(btnVeresiye);

            Button btnUrunEkle = new Button
            {
                Content = "+ ÜRÜN EKLE",
                Height = 45,
                Padding = new Thickness(12, 5, 12, 5),
                Margin = new Thickness(2, 1, 1, 1),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9C27B0")),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };
            btnUrunEkle.Click += (s, e) => UrunEkleEkraniAc();
            PnlKategoriler.Children.Add(btnUrunEkle);

            Button btnZ = new Button
            {
                Content = "Z RAPORU",
                Height = 45,
                Padding = new Thickness(12, 5, 12, 5),
                Margin = new Thickness(2, 1, 1, 1),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D9534F")),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };
            btnZ.Click += (s, e) => GunSonuRaporuAc();
            PnlKategoriler.Children.Add(btnZ);        }

        private void UrunEkleEkraniAc()
        {
            List<string> kategoriler = new List<string> { "ÜST GİYİM", "ALT GİYİM", "DIŞ GİYİM", "AKSESUAR" };
            FormUrunEkle frm = new FormUrunEkle(kategoriler);
            if (frm.ShowDialog() == true && frm.YeniUrun != null)
            {
                tumUrunler.Add(frm.YeniUrun);
                UrunleriYukle(aktifKategori);
            }
        }

        private void KategoriButon_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                aktifKategori = btn.Tag.ToString();
                UrunleriYukle(aktifKategori);
            }
        }

        private void UrunleriYukle(string kategori)
        {
            GridUrunler.Children.Clear();

            var filtrelenmisUrunler = kategori == "TÜMÜ"
                ? tumUrunler
                : tumUrunler.Where(u => u.Kategori == kategori).ToList();

            foreach (var u in filtrelenmisUrunler)
            {
                Button btnUrun = new Button
                {
                    Content = $"{u.UrunAdi}\n{u.Fiyat:N2} ₺",
                    Height = 80,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    Margin = new Thickness(1),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D2D30")),
                    Foreground = Brushes.White,
                    FontSize = 13,
                    FontWeight = FontWeights.Bold,
                    Tag = u
                };
                btnUrun.Click += UrunButon_Click;
                GridUrunler.Children.Add(btnUrun);
            }
        }

        private void Numpad_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                TxtBarkod.Text += btn.Content.ToString();
                TxtBarkod.Focus();
                TxtBarkod.CaretIndex = TxtBarkod.Text.Length;
            }
        }

        private void TxtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !string.IsNullOrWhiteSpace(TxtBarkod.Text))
            {
                string girilenBarkod = TxtBarkod.Text.Trim();
                var bulunanUrun = tumUrunler.FirstOrDefault(u => u.Barkod == girilenBarkod);

                if (bulunanUrun != null)
                {
                    SepeteEkle(bulunanUrun.UrunAdi, 1, bulunanUrun.Fiyat);
                }
                else
                {
                    MessageBox.Show("Girilen barkoda ait ürün bulunamadı!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                TxtBarkod.Clear();
            }
        }

        private void UrunButon_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is UrunModel urun)
            {
                SepeteEkle(urun.UrunAdi, 1, urun.Fiyat);
            }
        }

        private void SepeteEkle(string urunAdi, decimal miktar, decimal fiyat)
        {
            Sepet.Add(new SepetElemani
            {
                UrunAdi = urunAdi,
                Miktar = miktar,
                BirimFiyat = fiyat,
                Toplam = miktar * fiyat
            });

            genelToplam += miktar * fiyat;
            LblToplamTutar.Text = $"{genelToplam:N2} ₺";
        }

        private void BtnNakit_Click(object sender, RoutedEventArgs e)
        {
            if (SepetKontrol())
            {
                GunlukNakitToplam += genelToplam;
                TamamlaSatis("Nakit");
            }
        }

        private void BtnKart_Click(object sender, RoutedEventArgs e)
        {
            if (SepetKontrol())
            {
                GunlukKartToplam += genelToplam;
                TamamlaSatis("Kredi Kartı");
            }
        }

        private void BtnVeresiye_Click(object sender, RoutedEventArgs e)
        {
            if (!SepetKontrol()) return;

            Window veresiyePenceresi = new Window
            {
                Title = "Veresiye Satış - Müşteri Bilgileri",
                Width = 350,
                Height = 320,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize
            };

            StackPanel panel = new StackPanel { Margin = new Thickness(15) };

            panel.Children.Add(new TextBlock { Text = "Adı Soyadı:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 3) });
            TextBox txtAdSoyad = new TextBox { Height = 30, Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(txtAdSoyad);

            panel.Children.Add(new TextBlock { Text = "Telefon Numarası:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 3) });
            TextBox txtTelefon = new TextBox { Height = 30, Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(txtTelefon);

            panel.Children.Add(new TextBlock { Text = "Adres:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 3) });
            TextBox txtAdres = new TextBox { Height = 50, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 15) };
            panel.Children.Add(txtAdres);

            Button btnKaydet = new Button
            {
                Content = "Veresiyeyi Tamamla",
                Height = 40,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0AD4E")),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };

            bool islemBasarili = false;

            btnKaydet.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
                {
                    MessageBox.Show("Ad Soyad ve Telefon alanları boş bırakılamaz!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                islemBasarili = true;
                veresiyePenceresi.Close();
            };

            panel.Children.Add(btnKaydet);
            veresiyePenceresi.Content = panel;
            veresiyePenceresi.ShowDialog();

            if (islemBasarili)
            {
                GunlukVeresiyeToplam += genelToplam;

                VeresiyeListesi.Add(new VeresiyeMusteri
                {
                    AdSoyad = txtAdSoyad.Text,
                    Telefon = txtTelefon.Text,
                    Adres = txtAdres.Text,
                    Tutar = genelToplam,
                    Tarih = DateTime.Now
                });

                MessageBox.Show($"Veresiye satış başarıyla kaydedildi.\n\nMüşteri: {txtAdSoyad.Text}\nTelefon: {txtTelefon.Text}\nTutar: {genelToplam:N2} ₺", "Veresiye Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                SatisTemizle();
            }
        }

        private void BtnDiger_Click(object sender, RoutedEventArgs e)
        {
            if (!SepetKontrol()) return;

            FormTahsilat frm = new FormTahsilat(genelToplam);
            frm.ShowDialog();

            if (frm.IslemBasarili)
            {
                decimal indirim = genelToplam - frm.IndirimliToplam;
                GunlukIndirimToplam += indirim;
                GunlukNakitToplam += frm.IndirimliToplam;

                SatisTemizle();
            }
        }

        public void GunSonuRaporuAc()
        {
            FormGunSonu frm = new FormGunSonu(GunlukNakitToplam, GunlukKartToplam, GunlukVeresiyeToplam, GunlukIndirimToplam);
            frm.ShowDialog();
        }

        private bool SepetKontrol()
        {
            if (Sepet.Count == 0)
            {
                MessageBox.Show("Sepette ürün yok!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void TamamlaSatis(string odemeTipi)
        {
            MessageBox.Show($"Satış {odemeTipi} ile başarıyla tamamlandı.\nTutar: {genelToplam:N2} ₺", "Satış Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            SatisTemizle();
        }

        private void SatisTemizle()
        {
            Sepet.Clear();
            genelToplam = 0;
            LblToplamTutar.Text = "0.00 ₺";
        }

        private void BtnIptal_Click(object sender, RoutedEventArgs e)
        {
            SatisTemizle();
        }
    }

    public class SepetElemani
    {
        public string UrunAdi { get; set; } = string.Empty;
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal Toplam { get; set; }
    }

    public class UrunModel
    {
        public string Barkod { get; set; } = string.Empty;
        public string UrunAdi { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public string Kategori { get; set; } = string.Empty;
    }

    public class VeresiyeMusteri
    {
        public string AdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }
    }
}