using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace EvrenselPOS
{
    public partial class FormGunSonu : Window
    {
        private readonly decimal nakit;
        private readonly decimal kart;
        private readonly decimal veresiye;
        private readonly decimal indirim;

        public FormGunSonu(decimal nakit, decimal kart, decimal veresiye, decimal indirim)
        {
            InitializeComponent();

            this.nakit = nakit;
            this.kart = kart;
            this.veresiye = veresiye;
            this.indirim = indirim;

            LblTarih.Text = DateTime.Now.ToString("dd.MM.yyyy");
            LblNakitZ.Text = $"{nakit:N2} ₺";
            LblKartZ.Text = $"{kart:N2} ₺";
            LblIndirimZ.Text = $"{indirim:N2} ₺";

            decimal genelCiro = nakit + kart + veresiye;
            LblCiroZ.Text = $"{genelCiro:N2} ₺";

            KasadaOlmasiGerekeniHesapla();
        }

        private void TxtSabahDevir_TextChanged(object sender, TextChangedEventArgs e)
        {
            KasadaOlmasiGerekeniHesapla();
        }

        private void KasadaOlmasiGerekeniHesapla()
        {
            if (LblKasadaNakit == null || TxtSabahDevir == null) return;

            string metin = TxtSabahDevir.Text.Replace("₺", "").Trim();
            decimal.TryParse(metin, out decimal sabahDevir);

            decimal kasadaOlmasiGereken = sabahDevir + nakit;
            LblKasadaNakit.Text = $"{kasadaOlmasiGereken:N2} ₺";
        }

        private void BtnYazdir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string masaustu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string dosyaAdi = $"ZRaporu_{DateTime.Now:dd-MM-yyyy_HH-mm}.txt";
                string tamYol = Path.Combine(masaustu, dosyaAdi);

                string metin = RaporMetniOlustur();

                File.WriteAllText(tamYol, metin, Encoding.UTF8);

                MessageBox.Show($"Rapor masaüstüne kaydedildi:\n\n{dosyaAdi}", "Rapor Kaydedildi", MessageBoxButton.OK, MessageBoxImage.Information);

                Process.Start(new ProcessStartInfo(tamYol) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor kaydedilirken bir hata oluştu:\n{ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string RaporMetniOlustur()
        {
            decimal genelCiro = nakit + kart + veresiye;
            string sabahDevirMetin = TxtSabahDevir.Text.Replace("₺", "").Trim();
            decimal.TryParse(sabahDevirMetin, out decimal sabahDevir);
            decimal kasadaOlmasiGereken = sabahDevir + nakit;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("         EVRENSEL POS - GÜNLÜK Z RAPORU");
            sb.AppendLine("==========================================");
            sb.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine("------------------------------------------");
            sb.AppendLine("SATIŞ ÖZETİ");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"Toplam Nakit Satış   : {nakit,12:N2} ₺");
            sb.AppendLine($"Toplam Kart Satış    : {kart,12:N2} ₺");
            sb.AppendLine($"Toplam Veresiye      : {veresiye,12:N2} ₺");
            sb.AppendLine($"Toplam İndirim       : {indirim,12:N2} ₺");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"GENEL TOPLAM CİRO    : {genelCiro,12:N2} ₺");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine();
            sb.AppendLine("KASA DEVİR KONTROLÜ");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"Sabah Kasa Devir     : {sabahDevir,12:N2} ₺");
            sb.AppendLine($"Kasada Olması Gereken: {kasadaOlmasiGereken,12:N2} ₺");
            sb.AppendLine("==========================================");

            return sb.ToString();
        }

        private void BtnKapat_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}