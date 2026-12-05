namespace ITP._136.FinalProject
{
    using static System.Console;
    internal class Program
    {
        /*  Final Project – Programming is FUN
        This program is intended to bridge the gap between ITP 136 and ITD 130. A main assignment in ITD 130 was a Vet Appointment
        database. This program accepts input for pet owners, pets, veterinarians, and creating appointments. Sample data is included
        to test the display output and connect pets to owners and pets and vets to appointments. The base class (Super Class) of Person
        provides inherited properties to Owner and Vet. */

        static void Main(string[] args)
        {
            List<Owner> OwnerList = new List<Owner>();              // declare new empty list of Owner objects
            List<Vet> VetList = new List<Vet>();                    // declare new empty list of Vet objects
            List<Pet> PetList = new List<Pet>();                    // declare new empty list of Pet objects
            List<Appointment> ApptList = new List<Appointment>();   // declare new empty list of Appointment objects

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

            PetList.Add(new Pet("Binky", "Dog", 201, OwnerList[0]));    // retrieves an existing Owner reference using the list index
            PetList.Add(new Pet("Obe", "Bird", 202, OwnerList[1]));
            PetList.Add(new Pet("Whiskers", "Cat", 203, OwnerList[2]));
            PetList.Add(new Pet("Matthias", "Mouse", 204, OwnerList[3]));
            PetList.Add(new Pet("Rocky", "Dog", 205, OwnerList[0]));

            ApptList.Add(new Appointment(1001, new DateTime(2026, 12, 15, 9, 30, 0), PetList[0], VetList[0], "Annual examination")); // list indexes point to appropriate reference
            ApptList.Add(new Appointment(1002, new DateTime(2026, 12, 10, 14, 0, 0), PetList[1], VetList[2], "Vaccinations"));
            ApptList.Add(new Appointment(1003, new DateTime(2026, 12, 18, 11, 15, 0), PetList[2], VetList[1], "Dental examination"));
            ApptList.Add(new Appointment(1004, new DateTime(2026, 12, 8, 10, 45, 0), PetList[0], VetList[3], "Follow-up examination"));
            ApptList.Add(new Appointment(1005, new DateTime(2026, 12, 10, 15, 30, 0), PetList[1], VetList[0], "Ear infection"));

            WelcomePrompt();

            MainMenu(OwnerList, PetList, VetList, ApptList); // pulls in initalized and populated lists to use in MainMenu method
        }

        static void WelcomePrompt() // User greeting
        {
            WriteLine("Welcome to Mac's Medicine for Mutts and Meows");
        }

        static void PopulateOwner(List<Owner> OwnerList)  // pulls data in from user for a new object of Owner class; fn, ln,address, ownerId
        {
            WriteLine("How many Owners do you want to add? ");
            int ownerCount = ValidateInt();

            for (int q = 0; q < ownerCount; q++) // iterates through user defined number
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

                WriteLine($"*** Owner {o.FirstName} {o.LastName} successfully added"); // displays confirmation
            }
        }

        static void PopulateVet(List<Vet> VetList) // pulls in data from user for a new Vet object: fn, ln, address, empId 
        {
            WriteLine("How many Vets do you want to add? ");
            int vetCount = ValidateInt();

            for (int x = 0; x < vetCount; x++) // iterates through user defined number
            {
                WriteLine("Please Enter the Vet's first name: ");
                string fn = ReadLine();

                WriteLine("Please Enter the Vet's last name: ");
                string ln = ReadLine();

                WriteLine("Please Enter the Vet's address: ");
                string address = ReadLine();

                WriteLine("Please Enter the Vet employee ID: ");
                int empId = ValidateInt();

                Vet v = new Vet(fn, ln, address, empId); // creates new Vet object 
                VetList.Add(v); // adds Vet v to list

                WriteLine($"*** Vet {v.FirstName} {v.LastName} successfully added"); // displays confirmation
            }
        }

        static void PopulatePet(List<Pet> PetList, List<Owner> OwnerList) // requests user data to populate a new Pet object; petName, petSpecies, petId, Owner petOwner
        {
            WriteLine("How many Pets do you want to add? ");
            int petCount = ValidateInt();

            for (int y = 0; y < petCount; y++) // iterates through user defined number
            {
                Owner? petOwner = null; // declares a nullable Owner reference variable, null until while loop completes

                WriteLine("Please Enter the Pet's name: ");
                string petName = ReadLine();

                WriteLine("Please Enter the Pet's Species and/or Breed: ");
                string petSpecies = ReadLine();

                WriteLine("Please enter the Pet's Id: ");
                int petId = ValidateInt();

                WriteLine("Please Enter the OwnerId from Owner List: ");
                DisplayOwners(OwnerList); // display all owners to choose id
                int ownerId = ValidateInt();

                while (petOwner == null) // loops until petOwner has an object reference
                {
                    foreach (Owner o in OwnerList) // loops through OwnerList
                    {
                        if (o.OwnerId == ownerId) // if the owner's ID matches the user's entered ID,
                        {
                            WriteLine(o.FirstName + " " + o.LastName);  // display that owner's name.
                            petOwner = o;       // assigns the reference of the existing Owner object to petOwner.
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
                WriteLine($"*** Pet {p.PetName} belonging to {p.PetOwner.FirstName} {p.PetOwner.LastName} successfully added"); // confirms the addition to the list
            }
        }

        static void PopulateAppt(List<Appointment> ApptList, List<Pet> PetList, List<Vet> VetList) // creates new appointments by linking existing Pet and Vet objects with user input
            // (int apptID, DateTime apptDateTime, Pet apptPet, Vet apptVet, string apptReason)
        {
            WriteLine("How many Appointments do you need to create? ");
            int apptCount = ValidateInt(); // variable to add corresponding number of appointments

            for (int z = 0; z < apptCount; z++) // loop to go through each addition of new Appt object
            {
                Pet? apptPet = null; // declares a nullable Pet reference variable, null until while loop completes 
                Vet? apptVet = null; // declares a nullable Vet reference variable, null until while loop completes

                int apptID = ApptList.Max(a => a.ApptID) + 1; // adds one to the max existing apptID for next appointment

                WriteLine("Please enter the Appointment Date: "); // prompts the user to enter a date and time for the appointment
                DateTime apptDateTime = ValidateDate(); // goes to ValidateDate method to verify input

                WriteLine("Please enter the Pet for the appointment: ");
                DisplayPets(PetList); // displays a list of existing pets
                int petId = ValidateInt(); // assigns local scope int petId, held to match the list of shown pets in the foreach loop

                while (apptPet == null) // repeats until apptPet references an existing Pet object
                {
                    foreach (Pet p in PetList) // loops through Pet objects in List
                    {
                        if (p.PetId == petId) // compares user input to existing p.PetId
                        {
                            WriteLine($"*** Pet {p.PetName} confirmed");  // Displays the pet name for appointment
                            apptPet = p; // assigns looped matched referenced 'p' object to apptPet
                        }
                    }
                    if (apptPet == null) // if apptPet = p was not assigned in previous foreach loop, prompts user for data entry again
                    {
                        WriteLine("Please enter a valid Pet ID: ");
                        petId = ValidateInt();
                    }
                }

                WriteLine("Please enter the Vet for the Pet appointment: ");
                DisplayVets(VetList); // displays the list of existing Vets
                int vetId = ValidateInt(); // assigns local scope int VetId, held to match the list of shown vets in the foreach loop

                while (apptVet == null) // repeats until apptVet references an existing Vet object
                {
                    foreach (Vet v in VetList) // loops through Vet objects in List
                    {
                        if (v.EmpId == vetId) // compares user input to existing v.EmpId
                        {
                            apptVet = v;
                            WriteLine($"*** Confirmed {v.FirstName} {v.LastName}");  // displays the Vet Name
                        }
                    }
                    if (apptVet == null) // apptVet = v was not assigned in previous foreach loop, prompts user for data entry again
                    {
                        WriteLine("Please enter a valid Vet ID: ");
                        vetId = ValidateInt();
                    }
                }
                WriteLine("Please enter the reason for the visit: "); // enter a string of characters for visit reason
                string apptReason = ReadLine();

                Appointment a = new Appointment(apptID, apptDateTime, apptPet, apptVet, apptReason); // creates new Appointment object
                ApptList.Add(a); // adds object to the ApptList
                WriteLine($"*** Pet {a.ApptPet.PetName} confirmed for {a.ApptDateTime} for {apptReason} "); // confirms pet name, dateTime, and reason for visit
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
            return validInt; // returns a valid integer
        }
        static DateTime ValidateDate()   // Validates date entered best approach is MM-dd-yyyy hh:mm format
        {
            DateTime apptDate; // declare DateTime data type with apptDate as variable
            string date = ReadLine();
            bool valid = DateTime.TryParse(date, out apptDate); // declares boolean valid while trying to parse user input as date format

            while (!valid) // loops until valid input is given 
            {
                WriteLine("Please enter a proper date and time format, Such as 05-30-2027 12:30 PM : ");
                date = ReadLine();
                valid = DateTime.TryParse(date, out apptDate);
            }
            return apptDate; // returns DateTime apptDate to method that called it
        }





        static void DisplayPets(List<Pet> PetList) // display all pets and their associated owner information using PetOwner property 
        {
            WriteLine("Pets:");
            WriteLine("{0,15}{1,25}{2,10}{3,25}", "Name", "Species or Breed", "Pet Id", "Owner Name / Id");

            foreach (Pet p in PetList.OrderBy(pet => pet.PetName))
            {
                WriteLine("{0,15}{1,25}{2,10}{3,25}", p.PetName, p.PetSpecies, p.PetId, p.PetOwner.FirstName + " " + p.PetOwner.LastName + " " + p.PetOwner.OwnerId);
            }
        }

        static void DisplayOwners(List<Owner> OwnerList) // displays list of pet owners
        {
            WriteLine("Owners: ");
            WriteLine("{0,15}{1,15}{2,30}{3,15}", "First Name", "Last Name", "Address", "OwnerId");

            foreach (Owner o in OwnerList.OrderBy(owner => owner.LastName))
            {
                WriteLine("{0,15}{1,15}{2,30}{3,15}", o.FirstName, o.LastName, o.Address, o.OwnerId);
            }
        }

        static void DisplayVets(List<Vet> VetList) // displays list of vets
        {
            WriteLine("Vets: ");
            WriteLine("{0,15}{1,15}{2,30}{3,15}", "First Name", "Last Name", "Address", "EmpId");

            foreach (Vet v in VetList.OrderBy(vet => vet.LastName))
            {
                WriteLine("{0,15}{1,15}{2,30}{3,15}", v.FirstName, v.LastName, v.Address, v.EmpId);
            }
        }

        static void DisplayAppts(List<Appointment> ApptList) // displays all appointments and associated ApptPet and ApptVet properties
        {
            WriteLine("Appointments: ");
            WriteLine("{0,10}{1,28}{2,18}{3,15}{4,40}", "Appt ID", "Appt Date", "Pet Name", "Vet Name", "Reason");
            foreach (Appointment a in ApptList.OrderBy(appt => appt.ApptDateTime)) // sorts appts by date and time for visual effect
            {
                WriteLine("{0,10}{1,28}{2,18}{3,15}{4,40}", a.ApptID, a.ApptDateTime, a.ApptPet.PetName, a.ApptVet.LastName, a.ApptReason);
            }
        }

        static void MainMenu(List<Owner> OwnerList, List<Pet> PetList, List<Vet> VetList, List<Appointment> ApptList) // launches the main menu switch statements
        {
            while (true) // loop program to continuously add or view objects
            {
                try // handles exceptions during menu input and using switch cases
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
                            PopulateAppt(ApptList, PetList, VetList);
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
                            WriteLine("You have not entered a valid option. Please choose a number between 1-9 ");
                            break;
                    }
                }
                catch (FormatException e) // catches input that cannot be converted to an integer
                {
                    WriteLine($"Please enter a valid selection. Exception caught : {e.Message}");
                }
                catch (OverflowException e) // catches values outside the Int32 range
                {
                    WriteLine($"Please enter a smaller integer. Exception caught : {e.Message}");
                }
            }
        }
    }
}