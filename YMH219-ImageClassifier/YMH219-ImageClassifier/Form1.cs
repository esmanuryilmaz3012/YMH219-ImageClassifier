using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static YMH219_ImageClassifier.ImageClassifierModel;

namespace YMH219_ImageClassifier // Kendi dosyandaki namespace'i koru
{
    public partial class Form1 : Form
    {
        // Kullanıcının seçtiği görüntünün yolu. Başlangıçta boş.
        private string? secilenGorselYolu;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Sınıflandırılacak görüntüyü seçin";
            dialog.Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            // Kullanıcı "İptal" derse hiçbir şey yapmadan çık
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            secilenGorselYolu = dialog.FileName;
            GorseliGoster(secilenGorselYolu);
        }

        private void btnTahminEt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(secilenGorselYolu))
            {
                MessageBox.Show("Lütfen önce bir görüntü seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Dosyayı baytlara çevir
                byte[] goruntuVerisi = File.ReadAllBytes(secilenGorselYolu);

                // 2. Modele verilecek girdiyi hazırla
                var girdi = new ModelInput { ImageSource = goruntuVerisi };

                // 3. Tahmin yap ve en yüksek skorlu sonucu al
                var enIyi = ImageClassifierModel.PredictAllLabels(girdi).First();

                // 4. Sonucu arayüzde göster
                lblSonuc.Text = "Tahmin: " + enIyi.Key;
                lblGuven.Text = "Güven: %" + (enIyi.Value * 100).ToString("F1");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahmin yapılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GorseliGoster(string dosyaYolu)
        {
            // Dosya var mı kontrol et
            if (!File.Exists(dosyaYolu))
            {
                MessageBox.Show("Dosya bulunamadı: " + dosyaYolu, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Önceki görüntünün belleğini serbest bırak
                pbGorsel.Image?.Dispose();
                pbGorsel.Image = Image.FromFile(dosyaYolu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görüntü açılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}