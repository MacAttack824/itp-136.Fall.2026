namespace Module._14.HW.importingTextFiles
{
    using static System.Console;
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Store the .csv files in the proper folder within your project folder.  DONE, used add existing file from Solution Explorer, did not work,
             * had to add them to the net10.0 foldee */

            List<CakeOrders> OrderList = new List<CakeOrders>();

            WelcomePrompt();

            MakeOrder(OrderList);

            DisplayOrder(OrderList);

            //Bonus(10 points): This will take some research.Create code to allow the user to add items to your .csv file. */

            //AddDecoration();
            //AddDesign();

            ReadKey();
        }
        static void WelcomePrompt()
        {
            WriteLine("Welcome to Mac's Munchies and Mini Cakes");
        }

        static void MakeOrder(List<CakeOrders> OrderList)
        {
            var listOfDecorations = File.ReadLines("Decorations.csv").Select(line => new Decorations(line)).ToList();
            var listOfDesigns = File.ReadLines("Design.csv").Select(line => new Designs(line)).ToList();

            WriteLine("How many cakes to order today? ");
            int orderCount = ValidateInt();

            for (int x = 0; x < orderCount; x++)
            {
                WriteLine("Name this Cake Order: ");
                string name = ReadLine();

                WriteLine($"Lets get the decoration for item {x + 1}");
                foreach (Decorations d in listOfDecorations)
                {
                    WriteLine($"{d.DecorationID}\t{d.DecorationItem}");
                }

                int a = ValidateInt();
                string dec = listOfDecorations[a - 1].DecorationItem;

                WriteLine($"Lets get the and design for item {x + 1}");
                foreach (Designs s in listOfDesigns)
                {
                    WriteLine($"{s.DesignID}\t{s.DesignName}");
                }

                int b = ValidateInt();
                string des = listOfDesigns[b - 1].DesignName;

                OrderList.Add(new CakeOrders(name, dec, des));
            }
        }


        static void DisplayOrder(List<CakeOrders> OrderList)
        //Display the order back to the user. (5 points)
        {
            WriteLine("{0,-15}{1,-25}{2,-25}", "ORDER NAME", "CAKE DECORATION", "CAKE DESIGN");
            foreach (CakeOrders co in OrderList)
            {
                WriteLine("{0,-15}{1,-25}{2,-25}", co.OrderName, co.OrderDecoration, co.OrderDesign);
            }
        }

        //static void AddDecoration()
        //{
        //    WriteLine("Would you like to add your own design idea?");
        //    char addDecoration = Convert.ToChar(ReadLine());
        //    if (addDecoration == 'y')
        //    {
        //        File.AppendAllText();
        //    }

        //}

        //static void AddDesign()
        //{
        //    WriteLine("Would you like to add your own design idea?");
        //    char addDesign = Convert.ToChar(ReadLine());
        //    if (addDesign == 'y')
        //    {
        //        File.AppendAllText();
        //    }

        //}

        static int ValidateInt() // method for validating integer input from user
        {
            int validInt;  // declare int validInt variable
            string integer = ReadLine(); // read user input as string
            bool valid = int.TryParse(integer, out validInt); // declare bool to test if input can be changed to data type int. if passes valid == True, stores result in validInt

            while (!valid) // while boolean is false, loops while conversion is unsuccessful
            {
                WriteLine("Please enter valid integer"); // reiterate the requested input
                integer = ReadLine();
                valid = int.TryParse(integer, out validInt);
            }
            return validInt; // returns a valid integer
        }
    }
}
