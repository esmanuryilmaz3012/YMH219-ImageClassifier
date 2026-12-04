using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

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
            // Önce bir görüntü seçilmiş mi kontrol et
            if (string.IsNullOrEmpty(secilenGorselYolu))
            {
                MessageBox.Show("Lütfen önce bir görüntü seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Model adımına kadar geçici sonuç
            lblSonuc.Text = "Tahmin: (model henüz eklenmedi)";
            lblGuven.Text = "Güven: -";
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