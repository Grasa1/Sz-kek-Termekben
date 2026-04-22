namespace Székek_Termekben
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Room C19 = FileManager.ReadRoom("c19.txt");
            Console.WriteLine(C19);
        }
    }
}
