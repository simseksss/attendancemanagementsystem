using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace attendancemanagementsystem
{
    // Ogrenci sınıfı
    public class Ogrenci
    {
        // Özellikler
        public string Ad { get; set; }
        public string OgrenciNo { get; set; }
        public string Cinsiyet { get; set; }
        public Sinif OgrenciSinifi { get; set; }  // Öğrencinin okuduğu sınıf (Sinif nesnesi)

        // Constructor (Yapıcı metod)
        public Ogrenci(string ad, string ogrenciNo, string cinsiyet, Sinif ogrenciSinifi)
        {
            Ad = ad;
            OgrenciNo = ogrenciNo;
            Cinsiyet = cinsiyet;
            OgrenciSinifi = ogrenciSinifi;
        }

        // Parametresiz constructor (gerekirse kullanılabilir)
        public Ogrenci() { }

        // ToString metodu (öğrenci bilgisini yazdırmak için)
        public override string ToString()
        {
            return $"Ad: {Ad}, Öğrenci No: {OgrenciNo}, Cinsiyet: {Cinsiyet}, Sınıf: {OgrenciSinifi.SinifAdi}";
        }
    }

}
