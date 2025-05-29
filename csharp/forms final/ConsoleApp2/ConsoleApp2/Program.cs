namespace ConsoleApp2
{
    internal class Program
    {
        static int Enbuyuksayı(int sayı1, int sayı2)
        {
            if (sayı1 > sayı2)
                return sayı1;
            else
                return sayı2;
                
       
        }
        static void Main(string[] args)
        {
            Console.WriteLine("1. sayıyı giriniz");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("2. sayıyı giriniz");
            int b = Convert.ToInt32(Console.ReadLine());

            int enbuyuk = Enbuyuksayı(a, b);
            Console.WriteLine("en büyük sayı: " + Enbuyuksayı);

        }
     
    }
}
