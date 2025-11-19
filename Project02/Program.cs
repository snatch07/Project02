namespace Project02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string gender = "";
            string name = "";
            int height = 0;
            int weight = 0;


            Console.WriteLine("Hello, World!");
            Console.WriteLine();
            do
            {
                Console.Write("Please input your name: ");
                name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Invalid name! Try again.\n");
                }
            } while (string.IsNullOrWhiteSpace(name));

            name = Console.ReadLine();

            while (true)
            {
                Console.Write("Please, Input your gender (male/female): ");
                gender = Console.ReadLine();

                if (gender == "male" || gender == "female")
                {
                    break;
                }

                else Console.WriteLine("Invalid gender! Please type male or female");
            }

            do
            {
                Console.Write("Please input your height(cm) : ");
                height = Convert.ToInt16(Console.ReadLine());
                if(height <= 50 || height >= 300)
                {
                    Console.WriteLine("Invalid height! Try again.\n");
                }
            } while (height <= 50 || height >= 300);

            if (gender == "male")
            {
                weight = height - 100;
            }
            else if (gender == "female")
            {
                weight = height - 110;
            }

            Console.WriteLine("Hello, Welcome " + name);
            Console.WriteLine("Your ideal weight is : " + weight.ToString());

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
