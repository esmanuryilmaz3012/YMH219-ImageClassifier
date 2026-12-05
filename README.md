# YMH219-ImageClassifier

ML.NET ve Windows Forms kullanılarak geliştirilmiş, yüklenen bir görüntünün **kedi** mi **köpek** mi olduğunu tahmin eden masaüstü uygulaması.

## Kullanılan Teknolojiler

- C# / .NET (Windows Forms)
- ML.NET (`Microsoft.ML`, `Microsoft.ML.Vision`, `SciSharp.TensorFlow.Redist`)
- ML.NET Model Builder (görüntü sınıflandırma senaryosu)
- Visual Studio 2026

## Veri Seti ve Eğitim

- **Veri seti:** [Microsoft Cats vs Dogs](https://www.kaggle.com/datasets/shaunthesheep/microsoft-catsvsdogs-dataset) (Kaggle)
- **Kullanılan görüntü:** Her kategoriden 150 olmak üzere toplam 300 görüntü
- **Kategoriler:** `Kedi`, `Kopek`
- **Eğitim ortamı:** Yerel CPU
- **Eğitim süresi:** Yaklaşık 60 saniye
- **Metrik:** Micro-Accuracy

Veri seti proje klasörünün dışında tutulmuştur ve repoya eklenmemiştir.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/esmanuryilmaz3012/YMH219-ImageClassifier.git
   ```
2. `YMH219-ImageClassifier.sln` dosyasını Visual Studio ile açın.
3. NuGet paketlerinin otomatik yüklenmesini bekleyin. Gerekirse **Projeyi Yeniden Derle** yapın.
4. `F5` ile uygulamayı çalıştırın.
5. **Görüntü Seç** düğmesi ile bir kedi ya da köpek fotoğrafı seçin.
6. **Tahmin Et** düğmesine basın. Tahmin edilen etiket ve güven skoru altta görünür.

Model dosyası (`ImageClassifierModel.mlnet`) depoda bulunduğu için yeniden eğitmeye gerek yoktur.

## Temel Özellikler

- JPG, JPEG, PNG ve BMP görüntü seçme
- Seçilen görüntüyü PictureBox içinde gösterme (oran korunarak)
- Tahmin edilen kategori ve yüzde olarak güven skorunu gösterme
- Görüntü seçilmeden tahmin yapılmaya çalışıldığında uyarı
- Dosya bulunamadığında, bozuk görüntüde veya model yüklenemediğinde hata mesajı

## Ekran Görüntüleri

**Kedi tahmini (yüksek güven)**
![Kedi tahmini](screenshots/kedi-tahmin-1.png)

**Köpek tahmini (yüksek güven)**
![Köpek tahmini](screenshots/kopek-tahmin-1.png)

**Köpek tahmini (düşük güven)**
![Düşük güvenli köpek tahmini](screenshots/kopek-tahmin-2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Veri seti küçük olduğu için model yalnızca 300 görüntüyle eğitildi. Eğitim doğruluğu 1,0 çıkmış olsa da, bu değer yeni ve farklı fotoğraflarda aynı başarıyı garanti etmez.
- Görüntü açısı, ışık ve kadrajın değiştiği durumlarda tahmin güveni düşebilir.
- Uygulama yalnızca kedi ve köpek sınıflarını tanır. Başka bir nesne seçilirse de bunlardan birini tahmin eder.
- Kod tek bir Form içinde yazılmıştır. Gelecekte tahmin işlemi ayrı bir servis sınıfına taşınabilir.

----------------------------
- **Öğrenci:** Esmanur Yılmaz - 250541033
