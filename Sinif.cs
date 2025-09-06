using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace attendancemanagementsystem
{
    // Sinif sınıfı
    public class Sinif
    {
        // Özellikler
        public string SinifAdi { get; set; }
        public int ErkekOgrenciSayisi { get; set; }
        public int KizOgrenciSayisi { get; set; }
        public int ToplamOgrenciSayisi
        {
            get
            {
                return ErkekOgrenciSayisi + KizOgrenciSayisi;
            }
        }

        // Constructor (Yapıcı metod)
        public Sinif(string sinifAdi, int erkekOgrenciSayisi, int kizOgrenciSayisi)
        {
            SinifAdi = sinifAdi;
            ErkekOgrenciSayisi = erkekOgrenciSayisi;
            KizOgrenciSayisi = kizOgrenciSayisi;
        }

        // ToString metodu (sinif bilgisini yazdırmak için)
        public override string ToString()
        {
            return $"Sınıf: {SinifAdi}, Erkek Öğrenci Sayısı: {ErkekOgrenciSayisi}, Kız Öğrenci Sayısı: {KizOgrenciSayisi}, Toplam Öğrenci Sayısı: {ToplamOgrenciSayisi}";
        }
    }
}
