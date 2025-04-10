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
        if (TCNo.Length != 11 || !TCNo.All(char.IsDigit) || TCNo[0] == '0')
        {
            throw new Exception("T.C. Kimlik Numarası Geçersiz!");
        }
        if (AylikGelir <= 0)
        {
            Console.WriteLine("Uyarı: Gelir değeri hatalı! Varsayılan gelir atanıyor.");
            AylikGelir = 3000;
        }
    }

    public abstract void CalisanBilgiYazdir();
}

public class AkademikPersonel : Calisan
{
    public string AkademikUnvan { get; set; }
    public List<string> Makaleler { get; set; }

    public AkademikPersonel(string ad, string tcNo, double aylikGelir, string unvan)
        : base(ad, tcNo, aylikGelir)
    {
        AkademikUnvan = unvan;
        Makaleler = new List<string>();
    }

    public void MakaleEkle(string makale)
    {
        Makaleler.Add(makale);
    }

    public override void CalisanBilgiYazdir()
    {
        Console.WriteLine($"Ad: {Ad}, Unvan: {AkademikUnvan}, TC No: {TCNo}, Aylık Gelir: {AylikGelir}");
        if (Makaleler.Count > 0)
            Console.WriteLine($"Makaleler: {string.Join(", ", Makaleler)}");
    }
}

public class IdariPersonel : Calisan
{
    public string Gorev { get; set; }

    public IdariPersonel(string ad, string tcNo, double aylikGelir, string gorev)
        : base(ad, tcNo, aylikGelir)
    {
        Gorev = gorev;
    }

    public override void CalisanBilgiYazdir()
    {
        Console.WriteLine($"Ad: {Ad}, TC No: {TCNo}, Aylık Gelir: {AylikGelir}, Görev: {Gorev}");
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
        foreach (var calisan in Calisanlar)
        {
            calisan.CalisanBilgiYazdir();
            Console.WriteLine();
        }
        Console.WriteLine($"Toplam Gelir: {Calisanlar.Sum(c => c.AylikGelir)}");
        Console.WriteLine($"Ortalama Gelir: {Calisanlar.Average(c => c.AylikGelir)}");
    }

    public void MakalesiOlanlariListele()
    {
        var akademisyenler = Calisanlar.OfType<AkademikPersonel>().Where(a => a.Makaleler.Count > 0);
        foreach (var akademisyen in akademisyenler)
        {
            Console.WriteLine($"Ad: {akademisyen.Ad}, Unvan: {akademisyen.AkademikUnvan}, Makaleler: {string.Join(", ", akademisyen.Makaleler)}");
        }
    }

    public void GelirYukselt(int index, double miktar)
    {
        if (index >= 0 && index < Calisanlar.Count)
        {
            Calisanlar[index].AylikGelir += miktar;
            Console.WriteLine($"{Calisanlar[index].Ad} isimli çalışanın geliri {miktar} kadar artırıldı. Yeni geliri: {Calisanlar[index].AylikGelir}");
        }
    }

    public void GelirDusur(int index, double miktar)
    {
        if (index >= 0 && index < Calisanlar.Count && Calisanlar[index].AylikGelir - miktar >= 0)
        {
            Calisanlar[index].AylikGelir -= miktar;
            Console.WriteLine($"{Calisanlar[index].Ad} isimli çalışanın geliri {miktar} kadar düşürüldü. Yeni geliri: {Calisanlar[index].AylikGelir}");
        }
    }
}

public class Program
{
    public static void Main()
    {
        Universite uni = new Universite();

        AkademikPersonel akademisyen1 = new AkademikPersonel("Görkem Üstün", "10403264190", 62000, "Prof. Dr.");
        akademisyen1.MakaleEkle("Yazılım Test Türlerinin Sınıflandırılması ve Uygulama Alanları");
        uni.CalisanEkle(akademisyen1);

        IdariPersonel idari1 = new IdariPersonel("Berfin Koçer", "10403264190", 21000, "Öğrenci İşleri");
        uni.CalisanEkle(idari1);

        AkademikPersonel akademisyen2 = new AkademikPersonel("Kübra Öztürk", "10403264190", 52500, "Doç. Dr.");
        akademisyen2.MakaleEkle("Bulut Bilişimin Şirketlerdeki Kullanım Alanları");
        uni.CalisanEkle(akademisyen2);

        IdariPersonel idari2 = new IdariPersonel("Halis Küçük", "10403264190", 22000, "Sekreter");
        uni.CalisanEkle(idari2);

        AkademikPersonel akademisyen3 = new AkademikPersonel("Yusuf Gündüz", "10403264190", 48000, "Prof. Dr.");
        akademisyen3.MakaleEkle("Gömülü Sistemler ve Sanayi");
        uni.CalisanEkle(akademisyen3);

        // Çalışanları Listeleme
        uni.CalisanListele();

        // Makalesi Olanları Listeleme
        uni.MakalesiOlanlariListele();

        // Gelir Yükseltme Testi
        uni.GelirYukselt(0, 5000);

        // Gelir Düşürme Testi
        uni.GelirDusur(2, 3000);
    }
}
