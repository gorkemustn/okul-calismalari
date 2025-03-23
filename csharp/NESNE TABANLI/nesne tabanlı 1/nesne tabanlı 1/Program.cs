namespace nesne_tabanlı_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("1. sayıyı giriniz :");
            int sayı1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2. sayıyı giriniz :");
            int sayı2 = int.Parse(Console.ReadLine());
            Console.WriteLine("3. sayıyı giriniz :");
            int sayı3 = Convert.ToInt32(Console.ReadLine());

            int x = (sayı1 + sayı2 + sayı3);
            if (x > 100)
            {
                Console.WriteLine("sayıların toplamı büyük");
            }
            else if (x < 100)
            {
                Console.WriteLine("sayıların toplamı küçük");

            }
            else 
            {
                Console.WriteLine("sayı 100'e eşit");
            }
        }
    }
}
