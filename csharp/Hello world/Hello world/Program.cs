namespace Hello_world
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.Write("Adınız :");
            //string isim = Console.ReadLine();
            // Console.WriteLine("adınız buymuş:" + isim);

            // Console.Write("sayıyı giriniz");
            //string input = Console.ReadLine();
            //int sayı1 = int.Parse(input);
            // Console.Write("sayınız =" + sayı1);

            //Console.WriteLine("sayıyı gir ");
            //string input = Console.ReadLine();
            //int sayı1 = int.Parse(input);

            Console.Write("1. sayıyı giriniz : ");
            int sayı1  = int.Parse(Console.ReadLine());

            Console.Write("2. sayıyı giriniz : ");
            int sayı2 = Convert.ToInt32(Console.ReadLine());

            int toplam = (sayı1 + sayı2);

            Console.Write("sayılarınızın toplamı : " + toplam);





        }
    }
}
