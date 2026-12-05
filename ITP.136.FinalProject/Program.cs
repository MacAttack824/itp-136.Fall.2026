namespace ITP._136.FinalProject
{
    using static System.Console;
    using System.Globalization;
    internal class Program
    {
        /*  Final Project – Programming is FUN
        This program is intended to bridge the gap between ITP 136 and ITD 130. A main assignment in ITD 130 was a Vet Appointment
        database. This program accepts input for pet owners, pets, veterinarians, and creating appointments. Sample data is included
        to test the display and connect pets to owners and pets and vets to appointments. The base class (Super Class) of Person
        provides inherited properties with owner and vet. */

        //Comments (20 points)
        //Single-Line Comment on each method explaining what it does (10 points)

        //Exception Handling (20 points)


        static void Main(string[] args)
        {
            List<Owner> OwnerList = new List<Owner>(); // declare new empty list of Owner objects
            List<Vet> VetList = new List<Vet>();        // declare new empty list of Vet objects
            List<Pet> PetList = new List<Pet>();        // declare new empty list of Pet objects
            List<Appointment> ApptList = new List<Appointment>(); // declare new empty list of Appointment objects
            // sample data easier to see program work without user entering a LOT of data
            OwnerList.Add(new Owner("Mary", "Margaret", "345 House Lane", 15));
            OwnerList.Add(new Owner("Fred", "Flinstone", "456 Main Street", 27));
            OwnerList.Add(new Owner("Bob", "Burger", "789 Oak Avenue", 42));
            OwnerList.Add(new Owner("Martin", "Mister", "100 Redwall Abbey", 56));
            OwnerList.Add(new Owner("Susan", "Sheridan", "200 Mossflower Lane", 63));
            OwnerList.Add(new Owner("Thomas", "Tinnitus", "404 Woodland Road", 89));

            VetList.Add(new Vet("John", "Dolittle", "123 Animal Avenue", 101));
            VetList.Add(new Vet("James", "Herriot", "456 Yorkshire Road", 102));
            VetList.Add(new Vet("Abbess", "Germaine", "100 Abbey Lane", 103));
            VetList.Add(new Vet("Brother", "Methuselah", "200 Mossflower Road", 104));

            PetList.Add(new Pet("Binky", "Dog", 201, OwnerList[0]));    // List points to the index of Owner object to match pet to owner.  0 = Mary
            PetList.Add(new Pet("Obe", "Bird", 202, OwnerList[1]));     // index 1 = Fred 
            PetList.Add(new Pet("Whiskers", "Cat", 203, OwnerList[2]));
            PetList.Add(new Pet("Matthias", "Mouse", 204, OwnerList[3]));
            PetList.Add(new Pet("Rocky", "Dog", 205, OwnerList[0]));

            ApptList.Add(new Appointment(1001, new DateTime(2026, 12, 15, 9, 30, 0), PetList[0], VetList[0], "Annual examination")); // list indexes point to appropriate reference
            ApptList.Add(new Appointment(1002, new DateTime(2026, 12, 10, 14, 0, 0), PetList[1], VetList[2], "Vaccinations"));
            ApptList.Add(new Appointment(1003, new DateTime(2026, 12, 18, 11, 15, 0), PetList[2], VetList[1], "Dental examination"));
            ApptList.Add(new Appointment(1004, new DateTime(2026, 12, 8, 10, 45, 0), PetList[0], VetList[3], "Follow-up examination"));
            ApptList.Add(new Appointment(1005, new DateTime(2026, 12, 10, 15, 30, 0), PetList[1], VetList[0], "Ear infection"));

            WelcomePrompt();

            MainMenu(OwnerList, PetList, VetList, ApptList);
        }

        static void WelcomePrompt() // User greeting
        {
            WriteLine("Welcome to Mac's Medicine for Mutts and Meows");
        }

        static void PopulateOwner(List<Owner> OwnerList)  // pulls data in from user for a new object of Owner class; fn, ln,address, ownerId
        {
            WriteLine("How many Owners do you want to add? ");
            int ownerCount = ValidateInt();

            for (int q = 0; q < ownerCount; q++)
            {
                WriteLine("Please Enter the Owner's first name: ");
                string fn = ReadLine();

                WriteLine("Please Enter the Owner's last name: ");
                string ln = ReadLine();

                WriteLine("Please Enter the Owner's address: ");
                string address = ReadLine();

                WriteLine("Please Enter the Owner's ownerID: ");
                int ownerId = ValidateInt();

                Owner o = new Owner(fn, ln, address, ownerId); // creates new object Owner
                OwnerList.Add(o); // adds object to existing Owner List

                WriteLine($"Owner {o.FirstName} {o.LastName} successfully added");
            }
        }

        static void PopulateVet(List<Vet> VetList) // pulls in data from user for a new Vet object: fn, ln, address, empId 
        {
            WriteLine("How many Vets do you want to add? ");
            int vetCount = ValidateInt();

            for (int x = 0; x < vetCount; x++)
            {
                WriteLine("Please Enter the Vet's first name: ");
                string fn = ReadLine();

                WriteLine("Please Enter the Vet's last name: ");
                string ln = ReadLine();

                WriteLine("Please Enter the Vet's address: ");
                string address = ReadLine();

                WriteLine("Please Enter the Vet employee ID: ");
                int empId = ValidateInt();

                Vet v = new Vet(fn, ln, address, empId);
                VetList.Add(v);

                WriteLine($"Vet {v.FirstName} {v.LastName} successfully added");
            }
        }

        static void PopulatePet(List<Pet> PetList, List<Owner> OwnerList) // requests user data to populate a new Pet object; petName, petSpecies, petId, Owner petOwner
        {
            WriteLine("How many Pets do you want to add? ");
            int petCount = ValidateInt();

            for (int y = 0; y < petCount; y++)
            {
                Owner? petOwner = null;

                WriteLine("Please Enter the Pet's name: ");
                string petName = ReadLine();

                WriteLine("Please Enter the Pet's Species and/or Breed: ");
                string petSpecies = ReadLine();

                WriteLine("Please enter the Pet's Id: ");
                int petId = ValidateInt();

                WriteLine("Please Enter the OwnerId from Owner List: ");
                DisplayOwners(OwnerList);
                int ownerId = ValidateInt();

                while (petOwner == null)
                {
                    foreach (Owner o in OwnerList)
                    {
                        if (o.OwnerId == ownerId) // If the owner's ID matches the user's entered ID,
                        {
                            WriteLine(o.FirstName + " " + o.LastName);  // display that owner's name.
                            petOwner = o;       // Assigns the reference of the existing Owner object to petOwner.
                        }
                    }
                    if (petOwner == null) // if petOwner is still null after foreach loop, prompts another iteration of entering data and rerunning the while loop
                    {
                        WriteLine("Please enter a valid owner ID: ");
                        ownerId = ValidateInt();
                    }
                }
                Pet p = new Pet(petName, petSpecies, petId, petOwner); // creates new Pet object
                PetList.Add(p); // adds Pet object to existing list
                WriteLine($"Pet {p.PetName} belonging to {p.PetOwner.FirstName} {p.PetOwner.LastName} successfully added");
            }
        }

        static void PopulateAppt(List<Appointment> ApptList) // (int apptID, DateTime apptDateTime, Pet apptPet, Vet apptVet, string apptReason)
        {
            WriteLine("How many Appointments do you need to create? ");
            int apptCount = ValidateInt();

            for (int z = 0; z < apptCount; z++)
            {

                WriteLine("Please enter the Appointment Date: ");
                DateTime apptDateTime = ValidateDate();

                WriteLine("Please enter the Pet for the appointment: ");
                // TODO Pet apptPet = ReadLine();

                WriteLine("Please enter the Vet for the Pet appointment: ");
                // TODO Vet apptVet = ReadLine();

                WriteLine("Please enter the reason for the visit: ");
                // TODO Owner petOwner = ReadLine();
                // TODO Appointment a = new Appointment(apptID, apptDateTime, apptPet, apptReason);

                // TODO ApptList.Add(a);
            }
        }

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
            return validInt;
        }
        static DateTime ValidateDate()   // MM-dd-yyyy hh:mm
        {
            DateTime apptDate;
            string date = ReadLine();
            bool valid = DateTime.TryParse(date, out apptDate);

            while (!valid)
            {
                WriteLine("Please enter a proper date and time format, Such as 05-30-2027 12:30 PM : ");
                date = ReadLine();
                valid = DateTime.TryParse(date, out apptDate);
            }
            return apptDate;
        }

        static void DisplayPets(List<Pet> PetList) //(string petName, string petSpecies, int petId, Owner petOwner)
        {
            WriteLine("Pets:");
            WriteLine("{0,15}{1,25}{2,10}{3,25}", "Name", "Species or Breed", "Pet Id", "Owner Name / Id");

            foreach (Pet p in PetList)
            {
                WriteLine("{0,15}{1,25}{2,10}{3,25}", p.PetName, p.PetSpecies, p.PetId, p.PetOwner.FirstName + " " + p.PetOwner.LastName + " " + p.PetOwner.OwnerId);
            }
        }

        static void DisplayOwners(List<Owner> OwnerList)
        {
            WriteLine("Owners: ");
            WriteLine("{0,15}{1,15}{2,30}{3,15}", "First Name", "Last Name", "Address", "OwnerId");

            foreach (Owner o in OwnerList)
            {
                WriteLine("{0,15}{1,15}{2,30}{3,15}", o.FirstName, o.LastName, o.Address, o.OwnerId);
            }
        }

        static void DisplayVets(List<Vet> VetList)
        {
            WriteLine("Vets: ");
            WriteLine("{0,15}{1,15}{2,30}{3,15}", "First Name", "Last Name", "Address", "EmpId");

            foreach (Vet v in VetList)
            {
                WriteLine("{0,15}{1,15}{2,30}{3,15}", v.FirstName, v.LastName, v.Address, v.EmpId);
            }
        }

        static void DisplayAppts(List<Appointment> ApptList)
        {
            WriteLine("Appointments: ");
            WriteLine("{0,10}{1,28}{2,18}{3,15}{4,40}", "Appt ID", "Appt Date", "Pet Name", "Vet Name", "Reason");
            foreach (Appointment a in ApptList)
            {
                WriteLine("{0,10}{1,28}{2,18}{3,15}{4,40}", a.ApptID, a.ApptDateTime, a.ApptPet.PetName, a.ApptVet.LastName, a.ApptReason);
            }
        }

        static void MainMenu(List<Owner> OwnerList, List<Pet> PetList, List<Vet> VetList, List<Appointment> ApptList)
        {
            while (true)
            {
                try
                {
                    WriteLine("\n");
                    WriteLine("MAIN MENU  --  Please enter a number from the menu choices: ");
                    WriteLine("1-Add Owners,  2-Add Pets,  3-Add Vets,  4-Create Appointment");
                    WriteLine("5-View Owners, 6-View Pets, 7-View Vets, 8-View Appointments");
                    WriteLine("************************ 9- EXIT ****************************");
                    int userChoice = Convert.ToInt32(ReadLine());

                    switch (userChoice)
                    {
                        case 1:
                            PopulateOwner(OwnerList);
                            break;

                        case 2:
                            PopulatePet(PetList, OwnerList);
                            break;

                        case 3:
                            PopulateVet(VetList);
                            break;

                        case 4:
                            PopulateAppt(ApptList);
                            break;

                        case 5:
                            DisplayOwners(OwnerList);
                            break;

                        case 6:
                            DisplayPets(PetList);
                            break;

                        case 7:
                            DisplayVets(VetList);
                            break;

                        case 8:
                            DisplayAppts(ApptList);
                            break;

                        case 9:
                            return;

                        default:
                            WriteLine("You have not entered a valid option");
                            break;
                    }
                }
                catch (FormatException e)
                {
                    WriteLine($"Please enter a valid selection. Exception caught : {e.Message}");
                }
                catch (OverflowException e)
                {
                    WriteLine($"Please enter a smaller integer. Exception caught : {e.Message}");
                }
            }
        }
    }
}
