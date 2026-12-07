namespace Module._14.CW.importingFromFiles
{
    using static System.Console;
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Orders> orders = new List<Orders>();

            WriteLine("Welcome to the Ice Cream Shop");
            WriteLine("This program will show you flavors and toppings");
            WriteLine("Please pick one of each");

            char moreItems = 'y';
            int counter = 0;

            while (moreItems == 'y')
            {
                WriteLine($"Lets get the flavors and toppings for item {counter + 1}");

                collectOrder(ref orders);
                counter++;
                WriteLine("Would you like to continue? y/n");
                moreItems = Convert.ToChar(ReadLine());
            } // ends the while

            WriteLine("{0,-15}{1,-20}{2,-20}", "NAME", "FLAVOR", "TOPPING");

            foreach (Orders o in orders)
            {
                WriteLine("{0,-15}{1,-20}{2,-20}", o.OrderName, o.OrderFlavor, o.OrderTopping);
            }

            ReadKey();
        }

        public static void collectOrder(ref List<Orders> o)
        {
            var listOfFlavors = File.ReadLines("Flavors.csv").Select(line => new Flavors(line)).ToList();
            var listOfToppings = File.ReadLines("Toppings.csv").Select(line => new Toppings(line)).ToList();

            WriteLine("Name this order : ");
            string name = ReadLine();

            WriteLine("Which flavor would you like? ");

            foreach (Flavors f in listOfFlavors)
            {
                WriteLine($"{f.FlavorID}\t{f.FlavorName}");
            }

            int a = Convert.ToInt32(ReadLine());
            string flavor = listOfFlavors[a - 1].FlavorName;

            WriteLine("Which topping would you like? ");

            foreach (Toppings t in listOfToppings)
            {
                WriteLine($"{t.ToppingID}\t{t.ToppingName}");
            }

            int b = Convert.ToInt32(ReadLine());
            string topping = listOfToppings[b - 1].ToppingName;

            o.Add(new Orders(name, flavor, topping));
        }
    }
}
