using System;
using System.Collections.Generic;
using System.Linq;

public abstract class Calisan
{
    public string Ad { get; set; } 
    public string TCNo { get; set; } 
    public double AylikGelir { get; set; }

    protected Calisan(string ad, string tcNo, double aylikGelir)
    {
        Ad = ad; 
        TCNo = tcNo; 
        AylikGelir = aylikGelir; 
        DogrulamaYap();
    }

    private void DogrulamaYap()
    {
       
        if (TCNo.Length != 11)
        {
            throw new Exception("T.C. Kimlik Numarası 11 karakter olmalıdır!");
        }

        
        if (!TCNo.All(char.IsDigit))
        {
            throw new Exception("T.C. Kimlik Numarası sadece rakamlardan oluşmalıdır!");
        }

        
        if (TCNo[0] == '0')
        {
            throw new Exception("T.C. Kimlik Numarası 0 ile başlayamaz!");
        }

        
        if (AylikGelir <= 0)
        {
            Console.WriteLine("Uyarı: Geçersiz gelir değeri! Varsayılan gelir atanıyor.");
            AylikGelir = 3000; 
        }
    }

    
    public abstract void CalisanBilgiYazdir();
}


public class AkademikPersonel : Calisan
{
    public string AkademikUnvan { get; set; } 
    public List<string> Makaleler { get; set; } 

    public AkademikPersonel(string ad, string tcNo, double aylikGelir, string uzmanlikAlani)
        : base(ad, tcNo, aylikGelir)
    {
        AkademikUnvan = uzmanlikAlani; 
        Makaleler = new List<string>(); 
    }

    
    public void MakaleEkle(string proje)
    {
        Makaleler.Add(proje); 
    }

    
    public override void CalisanBilgiYazdir()
    {
        Console.WriteLine($"Uzmanlık Alanı: {AkademikUnvan}\nAd: {Ad}\nTC No: {TCNo}\nAylık Gelir: {AylikGelir}");
        if (Makaleler.Count > 0)
        {
            Console.WriteLine($"Makaleler: {string.Join(", ", Makaleler)}");
        }
        Console.WriteLine();
    }
}


public class IdariPersonel : Calisan
{
    public string Gorev { get; set; } 

    public IdariPersonel(string ad, string tcNo, double aylikGelir, string calismaAlanı)
        : base(ad, tcNo, aylikGelir)
    {
        Gorev = calismaAlanı; 
    }

    
    public override void CalisanBilgiYazdir()
    {
        Console.WriteLine($"Ad: {Ad}\nTC No: {TCNo}\nAylık Gelir: {AylikGelir}\nÇalışma Alanı: {Gorev}\n");
    }
}

public class Universite
{
    private List<Calisan> Calisanlar { get; set; } 

    public Universite()
    {
        Calisanlar = new List<Calisan>(); 
    }

    
    public void CalisanEkle(Calisan calisan)
    {
        Calisanlar.Add(calisan);
    }

    
    public void CalisanListele()
    {
        for (int i = 0; i < Calisanlar.Count; i++)
        {
            if (Calisanlar[i] is AkademikPersonel akademikPersonel)
            {
                Console.WriteLine($"{i + 1}. {akademikPersonel.AkademikUnvan}: {akademikPersonel.Ad} - TC No: {akademikPersonel.TCNo} - Aylık Gelir: {akademikPersonel.AylikGelir}");

                if (akademikPersonel.Makaleler.Count > 0)
                {
                    Console.WriteLine($"Makaleler: {string.Join(", ", akademikPersonel.Makaleler)}");
                }
            }
            else if (Calisanlar[i] is IdariPersonel idariPersonel)
            {
                Console.WriteLine($"{i + 1}. {idariPersonel.Ad} - TC No: {idariPersonel.TCNo} - Aylık Gelir: {idariPersonel.AylikGelir} - Çalışma Alanı: {idariPersonel.Gorev}");
            }
        }

      
        Console.WriteLine($"\nToplam Gelir: {ToplamGelirHesapla()}");
        Console.WriteLine($"Ortalama Gelir: {OrtalamaGelirHesapla()}\n");
    }

    
    public void MakalesiOlanlariListele()
    {
        Console.WriteLine("Makalesi Olan Akademik Personel Listesi:");
        foreach (var calisan in Calisanlar.OfType<AkademikPersonel>().Where(a => a.Makaleler.Count > 0))
        {
            Console.WriteLine($"Ad: {calisan.Ad}, Unvan: {calisan.AkademikUnvan}, Makaleler: {string.Join(", ", calisan.Makaleler)}");
        }
        Console.WriteLine();
    }

    
    public void GelirYukselt(int calisanIndex, double miktar)
    {
        if (calisanIndex >= 0 && calisanIndex < Calisanlar.Count)
        {
            Calisanlar[calisanIndex].AylikGelir += miktar; 
            Console.WriteLine($"{Calisanlar[calisanIndex].Ad} isimli çalışanın geliri {miktar} kadar artırıldı. Yeni geliri: {Calisanlar[calisanIndex].AylikGelir}");
        }
        else
        {
            Console.WriteLine("Geçersiz çalışan seçimi.");
        }
    }

    
    public void GelirDusur(int calisanIndex, double miktar)
    {
        if (calisanIndex >= 0 && calisanIndex < Calisanlar.Count)
        {
            if (Calisanlar[calisanIndex].AylikGelir - miktar >= 0)
            {
                Calisanlar[calisanIndex].AylikGelir -= miktar; 
                Console.WriteLine($"{Calisanlar[calisanIndex].Ad} isimli çalışanın geliri {miktar} kadar düşürüldü. Yeni geliri: {Calisanlar[calisanIndex].AylikGelir}");
            }
            else
            {
                Console.WriteLine("Gelir düşürme işlemi geçersiz. Gelir sıfırdan küçük olamaz.");
            }
        }
        else
        {
            Console.WriteLine("Geçersiz çalışan seçimi.");
        }
    }

    
    public double ToplamGelirHesapla()
    {
        return Calisanlar.Sum(c => c.AylikGelir); 
    }

    
    public double OrtalamaGelirHesapla()
    {
        return Calisanlar.Count > 0 ? Calisanlar.Average(c => c.AylikGelir) : 0; 
    }
}

public class Program
{
    public static void Main()
    {
        Universite sirket = new Universite(); 

       
        AkademikPersonel muhendis1 = new AkademikPersonel("Görkem Üstün", "10403264190", 45000, "Prof. Dr.");
        muhendis1.MakaleEkle("Makine Öğrenmesi Algoritmalarına Giriş ve Kullanım Alanları");
        muhendis1.MakaleEkle("Python ile Yapay Zeka Uygulamaları Geliştirme");
        sirket.CalisanEkle(muhendis1);

        IdariPersonel isci1 = new IdariPersonel("Halis Küçük", "10403264190", 20000, "Öğrenci İşleri");
        sirket.CalisanEkle(isci1);

        IdariPersonel isci2 = new IdariPersonel("Berfin Koçer", "10403264190", 24000, "Güvenlik");
        sirket.CalisanEkle(isci2);

        AkademikPersonel muhendis2 = new AkademikPersonel("Yusuf Gündüz", "10403264190", 50000, "Doç. Dr.");
        muhendis2.MakaleEkle("Sosyal Mühendislik Saldırıları ve Korunma Yolları");
        sirket.CalisanEkle(muhendis2);

        AkademikPersonel muhendis3 = new AkademikPersonel("Arda Güvendiren", "10403264190", 38000, "Arş. Gör.");
        muhendis3.MakaleEkle("Android Uygulama Geliştirmede Kotlin’in Avantajları");
        sirket.CalisanEkle(muhendis3);

        IdariPersonel isci3 = new IdariPersonel("liva Öztürk", "10403264190", 17000, "Sekreter");
        sirket.CalisanEkle(isci3);

        AkademikPersonel muhendis4 = new AkademikPersonel("Mehmet Özçelik", "10403264190", 51000, "Prof. Dr.");
        muhendis4.MakaleEkle("SQL vs NoSQL: Hangi Veritabanı Ne Zaman Kullanılır?");
        sirket.CalisanEkle(muhendis4);

        IdariPersonel isci4 = new IdariPersonel("Batuhan Erbay", "10403264190", 26000, "Laboratuvar Görevlisi");
        sirket.CalisanEkle(isci4);

        IdariPersonel isci5 = new IdariPersonel("Ferhat Alp", "10403264190", 16500, "Kütüphane");
        sirket.CalisanEkle(isci5);

        AkademikPersonel muhendis5 = new AkademikPersonel("Ahmed Şahinsoy", "10403264190", 28000, "Yard. Doç. Dr.");
        muhendis5.MakaleEkle("Debugging Teknikleri: Hataları Tespit Etmede Etkili Yöntemler");
        sirket.CalisanEkle(muhendis5);

        
        while (true)
        {
            sirket.CalisanListele(); 
            sirket.MakalesiOlanlariListele(); 
            Console.WriteLine("1. Çalışan Gelirini Yükselt\n2. Çalışan Gelirini Düşür\n0. Çıkış\nSeçiminizi yapın: ");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    Console.WriteLine("Gelirini artırmak istediğiniz çalışanı seçin:");
                    int calisanIndex;
                    if (int.TryParse(Console.ReadLine(), out calisanIndex))
                    {
                        calisanIndex -= 1; 
                        Console.WriteLine("Ne kadar yükseltmek istiyorsunuz?:");
                        double miktar;
                        if (double.TryParse(Console.ReadLine(), out miktar))
                        {
                            sirket.GelirYukselt(calisanIndex, miktar);
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz miktar girişi.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz çalışan numarası.");
                    }
                    break;
                case "2":
                    Console.WriteLine("Maaşını azaltmak istediğiniz çalışanı seçin:");
                    if (int.TryParse(Console.ReadLine(), out calisanIndex))
                    {
                        calisanIndex -= 1; 
                        Console.WriteLine("Ne kadar düşürmek istiyorsunuz?:");
                        double miktar;
                        if (double.TryParse(Console.ReadLine(), out miktar))
                        {
                            sirket.GelirDusur(calisanIndex, miktar);
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz miktar girişi.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz çalışan numarası.");
                    }
                    break;
                case "0":
                    return; 
                default:
                    Console.WriteLine("Geçersiz seçim.");
                    break;
            }
        }
    }
}