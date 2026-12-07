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
            var listOfDecorations = File.ReadLines("Decorations.csv").Select(line => new Decorations(line)).ToList();
            var listOfDesigns = File.ReadLines("Design.csv").Select(line => new Designs(line)).ToList();

            WelcomePrompt();

            MakeOrder(OrderList, listOfDecorations, listOfDesigns);

            DisplayOrder(OrderList);

            ReadKey();
        }
        static void WelcomePrompt()
        {
            WriteLine("Welcome to Mac's Munchies and Mini Cakes");
        }

        static void MakeOrder(List<CakeOrders> OrderList, List<Decorations> listOfDecorations, List<Designs> listOfDesigns)
        {
            WriteLine("How many cakes to order today? ");
            int orderCount = ValidateInt();

            for (int x = 0; x < orderCount; x++)
            {
                WriteLine("Name this Cake Order: ");
                string name = ReadLine();

                try
                {
                    WriteLine($"Available decorations for cake {name} are as follows");
                    foreach (Decorations d in listOfDecorations)
                    {
                        WriteLine($"{d.DecorationID}\t{d.DecorationItem}");
                    }
                    WriteLine("Would you like to add your own decoration idea?  y/n  :");
                    char addDecoration = ValidateChar();

                    if (addDecoration == 'y')
                    {
                        AddDecoration(listOfDecorations);
                    }

                    WriteLine("Enter the corresponding number for the decoration you would like");
                    int a = ValidateInt();
                    while (!(a >= 1 && a <= listOfDecorations.Count))
                    {
                        WriteLine("Enter a valid number from the list");
                        a = ValidateInt();
                    }
                    string dec = listOfDecorations[a - 1].DecorationItem;


                    WriteLine($"Available designs for cake {name} are as follows: ");
                    foreach (Designs s in listOfDesigns)
                    {
                        WriteLine($"{s.DesignID}\t{s.DesignName}");
                    }

                    WriteLine("Would you like to add your own design idea?  y/n  :");
                    char addDesign = ValidateChar();

                    if (addDesign == 'y')
                    {
                        AddDesign(listOfDesigns);
                    }

                    WriteLine("Enter the corresponding number for the design you would like");

                    int b = ValidateInt();
                    while (!(b >= 1 && b <= listOfDesigns.Count))
                    {
                        WriteLine("Enter a valid number from the list");
                        b = ValidateInt();
                    }
                    string des = listOfDesigns[b - 1].DesignName;

                    OrderList.Add(new CakeOrders(name, dec, des));
                }
                catch (FormatException e)
                {
                    WriteLine("Please enter a 'y' or 'n'" + " " + e.Message);
                }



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

        static void AddDecoration(List<Decorations> listOfDecorations)
        {
            WriteLine("What decoration would you like to add?");
            WriteLine("Please enter the next number in queue, followed by a comma and the decoration name with no space after the comma");
            string line = ReadLine();

            Decorations dec = new Decorations(line);
            listOfDecorations.Add(dec);

            File.AppendAllText(Path.Combine("Decorations.csv"), Environment.NewLine + line);
        }

        static void AddDesign(List<Designs> listOfDesigns)
        {
            WriteLine("Would you like to add your own design idea?");
            WriteLine("Please enter the next number in queue, followed by a comma and the design name with no space after the comma");
            string line = ReadLine();

            Designs des = new Designs(line);
            listOfDesigns.Add(des);

            File.AppendAllText(Path.Combine("Design.csv"), Environment.NewLine + line);
        }

        static int ValidateInt() // method for validating integer input from user
        {
            string integer = ReadLine(); // read user input as string
            bool valid = int.TryParse(integer, out int validInt); // declare bool to test if input can be changed to data type int. if passes valid == True, stores result in validInt

            while (!valid) // while boolean is false, loops while conversion is unsuccessful
            {
                WriteLine("Please enter valid integer"); // reiterate the requested input
                integer = ReadLine();
                valid = int.TryParse(integer, out validInt);
            }
            return validInt; // returns a valid integer
        }
        static char ValidateChar() // method for validating char input from user
        {
            string character = ReadLine();
            bool valid = char.TryParse(character, out char validChar); 

            while (!valid)
            {
                WriteLine("Please enter valid integer");
                character = ReadLine();
                valid = char.TryParse(character, out validChar);
            }
            return validChar;

        }
    }
}
