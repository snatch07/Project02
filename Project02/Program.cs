namespace Project02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string gender = "";
            int height = 0;
            int weight = 0;

            Console.WriteLine("Hello, World!");
            Console.WriteLine();
            Console.Write("Please, Input your gender Male or Female : ");
            gender = Console.ReadLine();

            Console.Write("Please input your height(cm) : ");
            height = Convert.ToInt16(Console.ReadLine());
            if (gender == "Male")
            {
                weight = height - 100;
            }
            else if (gender == "Female")
            {
                weight = height - 110;
            }
            

            Console.WriteLine("Your ideal weight is : " + weight.ToString());

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
