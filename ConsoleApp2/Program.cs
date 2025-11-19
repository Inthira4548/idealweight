namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            string name = "";
            int height = 0;
            string gender = "";
            int Weight = 0;

            Console.WriteLine("Hello, World!");
            Console.WriteLine();
            Console.Write(" please input your full name : ");
            name = Console.ReadLine();
            Console.Write(" please fill in your gender (M/F) : ");
            gender = Console.ReadLine();

            Console.WriteLine("Hello,welcom " + name);

            Console.Write(" please fill in you height (cm) : ");
            height = Convert.ToInt16(Console.ReadLine());
            if(gender == "F")
            {         Weight = height - 110 ;
            }
            else if (gender == "M")
            {
                Weight = height - 100;
            }
            else
            {
                Console.WriteLine("กรุณากรอกเพศเป็น 'M' หรือ 'F' เท่านั้น");
                return;
            }


            Console.WriteLine("your ideal weight is " + Weight.ToString());
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
