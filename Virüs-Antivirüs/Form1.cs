using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.Cryptography;

namespace Virüs_Antivirüs
{
    public partial class Form1 : Form
    {
        Scanner antivirusMotoru = new Scanner();
        string seciliKlasor = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnKlasorSec_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                seciliKlasor = fbd.SelectedPath;
                txtHedefKlasor.Text = seciliKlasor;
            }
        }

        private void btnVirusUret_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliKlasor))
            {
                MessageBox.Show("Lütfen önce bir klasör seçin!");
                return;
            }

            string zararliIcerik = "BU_DOSYA_VIRUSLUDUR";

            for (int i = 0; i < 5; i++)
            {
                string dosyaAdi = Path.Combine(seciliKlasor, $"tehlikeli_dosya_{i}.txt");
                File.WriteAllText(dosyaAdi, zararliIcerik);
            }

            File.WriteAllText(Path.Combine(seciliKlasor, "temiz_notlar.txt"), "Merhaba Dünya");

            lblDurum1.Text = "Durum: Test virüsleri oluşturuldu!";
        }

        private void btnTara_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliKlasor))
            {
                MessageBox.Show("Lütfen 'Virüs Simülatörü' sekmesinden bir klasör seçin.");
                return;
            }

            lstTespitEdilenler.Items.Clear();
            lblDurum2.Text = "Tarama yapılıyor...";
            progressBar1.Style = ProgressBarStyle.Marquee; 

            List<string> bulunanlar = antivirusMotoru.KlasoruTara(seciliKlasor);

            foreach (var dosya in bulunanlar)
            {
                lstTespitEdilenler.Items.Add(dosya);
            }

            progressBar1.Style = ProgressBarStyle.Blocks;
            lblDurum2.Text = $"Tarama bitti. {bulunanlar.Count} tehdit bulundu.";

            if (bulunanlar.Count > 0)
            {
                MessageBox.Show("Tehditler tespit edildi! Lütfen temizleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            if (lstTespitEdilenler.Items.Count == 0) return;

            int silinenSayisi = 0;

            foreach (var item in lstTespitEdilenler.Items)
            {
                string dosyaYolu = item.ToString();
                if (File.Exists(dosyaYolu))
                {
                    try
                    {
                        File.Delete(dosyaYolu);
                        silinenSayisi++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Hata: {dosyaYolu} silinemedi.\n{ex.Message}");
                    }
                }
            }
            lstTespitEdilenler.Items.Clear();
            MessageBox.Show($"{silinenSayisi} adet zararlı dosya temizlendi.", "Başarılı");
            lblDurum2.Text = "Sistem Güvenli.";
        }
        
    }

    public class Scanner
    {
        private VirusDatabase _db;
        public Scanner() { _db = new VirusDatabase(); }

        public List<string> KlasoruTara(string klasorYolu)
        {
            List<string> zararliDosyalar = new List<string>();
            if (string.IsNullOrEmpty(klasorYolu) || !Directory.Exists(klasorYolu)) return zararliDosyalar;

            string[] dosyalar = Directory.GetFiles(klasorYolu, "*.*", SearchOption.TopDirectoryOnly);

            foreach (var dosya in dosyalar)
            {
                try
                {
                    string imza = MD5Helper.DosyaHashHesapla(dosya);
                    if (_db.VirusMu(imza)) zararliDosyalar.Add(dosya);
                }
                catch { continue; }
            }
            return zararliDosyalar;
        }
    }

    public class VirusDatabase
    {
        private List<string> bilinenVirusler;
        public VirusDatabase()
        {
            bilinenVirusler = new List<string>();
            bilinenVirusler.Add("c0d4d1e7808ced1d4b4ec4f9abded0e7");
        }
        public bool VirusMu(string dosyaHash) { return bilinenVirusler.Contains(dosyaHash); }
    }

    public static class MD5Helper
    {
        public static string DosyaHashHesapla(string dosyaYolu)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(dosyaYolu))
                {
                    var hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }
        }
    }

}
