using System;
using System.Collections.Generic;
using System.Linq;

public abstract class Personel
{
    public string Isim { get; set; }
    public string TCKimlikNo { get; set; }
    public decimal AylikMaas { get; set; }

    public Personel(string isim, string tcKimlikNo, decimal aylikMaas)
    {
        if (!TCKimlikNoDogrulama(tcKimlikNo))
            throw new ArgumentException("Geçersiz T.C. Kimlik Numarası.");
        if (aylikMaas <= 0)
            throw new ArgumentException("Maaş bilgisi pozitif bir sayı olmalıdır.");

        Isim = isim;
        TCKimlikNo = tcKimlikNo;
        AylikMaas = aylikMaas;
    }

    private bool TCKimlikNoDogrulama(string tcKimlikNo)
    {
        // T.C. Kimlik No doğrulama algoritması
        if (tcKimlikNo.Length != 11) // TC no uzunluğu 11 olmalı
            return false;

        // TC numarası sadece sayılardan oluşmalı
        if (!tcKimlikNo.All(Char.IsDigit))
            return false;

        // İlk rakam 0 olamaz
        if (tcKimlikNo[0] == '0')
            return false;

        int[] arrTC = tcKimlikNo.Select(c => int.Parse(c.ToString())).ToArray();

        // 1. Adım: İlk 10 rakamın kontrolü
        int tekBasamaklarToplami = 0;
        int ciftBasamaklarToplami = 0;
        for (int i = 0; i < 9; i++)
        {
            if ((i + 1) % 2 != 0) // Tek basamaklar (1, 3, 5, 7, 9)
                tekBasamaklarToplami += arrTC[i];
            else // Çift basamaklar (2, 4, 6, 8)
                ciftBasamaklarToplami += arrTC[i];
        }

        // 2. Adım: 10. basamağın kontrolü
        int onuncuBasamakHesapla = ((tekBasamaklarToplami * 7) - ciftBasamaklarToplami) % 10;
        if (arrTC[9] != onuncuBasamakHesapla)
            return false;

        // 3. Adım: 11. basamağın kontrolü
        int toplam = arrTC.Take(10).Sum(); // İlk 10 basamağın toplamı
        int onbirinciBasamakHesapla = toplam % 10;
        if (arrTC[10] != onbirinciBasamakHesapla)
            return false;

        // Eğer tüm kontroller geçildiyse, doğru T.C. Kimlik No
        return true;
    }

    public abstract void BilgiYazdir();
}

public class AkademikPersonel : Personel
{
    public string Unvan { get; set; }
    public List<string> Makaleler { get; set; }

    public AkademikPersonel(string isim, string tcKimlikNo, decimal aylikMaas, string unvan, List<string> makaleler)
        : base(isim, tcKimlikNo, aylikMaas)
    {
        Unvan = unvan;
        Makaleler = makaleler;
    }

    public override void BilgiYazdir()
    {
        string makale = Makaleler != null && Makaleler.Count > 0 ? Makaleler[0] : "-";
        Console.WriteLine($"| {Isim,-15} | {Unvan,-15} | {AylikMaas,10:N2} TL | {makale,-15} |");
    }
}

public class IdariPersonel : Personel
{
    public string Gorev { get; set; }

    public IdariPersonel(string isim, string tcKimlikNo, decimal aylikMaas, string gorev)
        : base(isim, tcKimlikNo, aylikMaas)
    {
        Gorev = gorev;
    }

    public override void BilgiYazdir()
    {
        Console.WriteLine($"| {Isim,-15} | {Gorev,-15} | {AylikMaas,10:N2} TL | -            |");
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Personel> personeller = new List<Personel>
        {
            new AkademikPersonel("Ahmet Yılmaz", "30998461224", 15000.75m, "Prof.Dr.", new List<string>{"Makale 1"}),
            new AkademikPersonel("Mehmet Demir", "30998461224", 13500.50m, "Doç.Dr.", new List<string>{"Makale 3"}),
            new AkademikPersonel("Ayşe Kaya", "30998461224", 12000.00m, "Dr.", new List<string>{"Makale 4"}),
            new AkademikPersonel("Fatma Şahin", "30998461224", 11000.25m, "ÖğGör", new List<string>{"Makale 7"}),
            new AkademikPersonel("Zeynep Acar", "30998461224", 9500.75m, "ArsGor", new List<string>{"Makale 9"}),
            new IdariPersonel("Leyla Ersoy", "30998461224", 8900.00m, "Öğrenci İşleri"),
            new IdariPersonel("Hasan Bulut", "30998461224", 8500.50m, "Muhasebe"),
            new IdariPersonel("Cemal Duman", "30998461224", 9700.75m, "Satın Alma"),
            new IdariPersonel("Deniz Aydın", "30998461224", 9200.50m, "Personel"),
            new IdariPersonel("Seda Güneş", "30998461224", 8800.25m, "İdari İşler")
        };

        while (true)
        {
            Console.Clear();
            Console.WriteLine("| No | İsim           | T.C. Kimlik No  | Görev/Unvan     | Maaş         | Makale        |");
            Console.WriteLine("------------------------------------------------------------------------------------------------");
            for (int i = 0; i < personeller.Count; i++)
            {
                Console.WriteLine($"| {i + 1,2} | {personeller[i].Isim,-15} | {personeller[i].TCKimlikNo,-14} | {(personeller[i] is AkademikPersonel ? ((AkademikPersonel)personeller[i]).Unvan : ((IdariPersonel)personeller[i]).Gorev),-15} | {personeller[i].AylikMaas,10:N2} TL | {(personeller[i] is AkademikPersonel akademikPersonel ? akademikPersonel.Makaleler[0] : "-"),-15} |");
            }

            Console.WriteLine("\nİşlemler:");
            Console.WriteLine("1 - Maaş İşlemleri (Yükselt/Düşür)");
            Console.WriteLine("2 - Toplam Aylık Maaşı Hesapla");
            Console.WriteLine("3 - Aylık Ortalama Maaşı Hesapla");
            Console.WriteLine("4 - Tam Miktar Girme (Maaşı Değiştir)");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            if (secim == "0")
            {
                break;
            }
            else if (secim == "1")
            {
                Console.Write("Maaşını değiştirmek istediğiniz personelin numarasını giriniz: ");
                if (int.TryParse(Console.ReadLine(), out int personelNo) && personelNo >= 1 && personelNo <= personeller.Count)
                {
                    Console.WriteLine("1 - Maaş Yükseltmek İçin");
                    Console.WriteLine("2 - Maaş Düşürmek İçin");
                    Console.Write("Seçiminiz: ");
                    string maasSecim = Console.ReadLine();

                    if (maasSecim == "1")
                    {
                        Console.Write("Ne kadar maaş yükseltmek istiyorsunuz (TL): ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal zamMiktari) && zamMiktari > 0)
                        {
                            personeller[personelNo - 1].AylikMaas += zamMiktari;
                            Console.WriteLine("Maaş başarıyla yükseltildi.");
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz zam miktarı.");
                        }
                    }
                    else if (maasSecim == "2")
                    {
                        Console.Write("Ne kadar maaş düşürmek istiyorsunuz (TL): ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal dususMiktari) && dususMiktari > 0 && dususMiktari < personeller[personelNo - 1].AylikMaas)
                        {
                            personeller[personelNo - 1].AylikMaas -= dususMiktari;
                            Console.WriteLine("Maaş başarıyla düşürüldü.");
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz düşüş miktarı.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz seçim.");
                    }
                }
                else
                {
                    Console.WriteLine("Geçersiz personel numarası.");
                }
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
            else if (secim == "2")
            {
                decimal toplamMaas = personeller.Sum(p => p.AylikMaas); // Toplam maaşı hesaplar.
                Console.WriteLine($"Üniversitede görev yapan personelin toplam aylık maaşı: {toplamMaas:N2} TL");
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
            else if (secim == "3")
            {
                decimal ortalamaMaas = personeller.Average(p => p.AylikMaas);
                Console.WriteLine($"Üniversitede görev yapan personelin aylık ortalama maaşı: {ortalamaMaas:N2} TL");
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
            else if (secim == "4")
            {
                Console.Write("Maaşını değiştirmek istediğiniz personelin numarasını giriniz: ");
                if (int.TryParse(Console.ReadLine(), out int personelNo) && personelNo >= 1 && personelNo <= personeller.Count)
                {
                    Console.Write("Yeni maaşı giriniz (TL): ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal yeniMaas) && yeniMaas > 0)
                    {
                        personeller[personelNo - 1].AylikMaas = yeniMaas;
                        Console.WriteLine("Maaş başarıyla değiştirildi.");
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz maaş miktarı.");
                    }
                }
                else
                {
                    Console.WriteLine("Geçersiz personel numarası.");
                }
                Console.WriteLine("Devam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
        }
    }
}