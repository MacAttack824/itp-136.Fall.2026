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
            PopulateSampleData(OwnerList, PetList, VetList, ApptList); // used recently learned idea of importing files and data from a .csv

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

                int ownerId = OwnerList.Max(o => o.OwnerId) + 1;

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

                int empId = VetList.Max(v => v.EmpId) + 1;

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
                Owner? petOwner = null; // declares a nullable Owner reference variable

                WriteLine("Please Enter the Pet's name: ");
                string petName = ReadLine();

                WriteLine("Please Enter the Pet's Species and/or Breed: ");
                string petSpecies = ReadLine();

                int petId = PetList.Max(p => p.PetId) + 1;

                WriteLine("Please Enter the OwnerId from Owner List: ");
                DisplayOwners(OwnerList); // display all owners to choose id
                int ownerId = ValidateInt();

                petOwner = FindOwner(OwnerList, ownerId);

                Pet p = new Pet(petName, petSpecies, petId, petOwner); // creates new Pet object
                PetList.Add(p); // adds Pet object to existing list
                WriteLine($"*** Pet {p.PetName} belonging to {p.PetOwner.FirstName} {p.PetOwner.LastName} successfully added"); // confirms the addition to the list
            }
        }

        static void PopulateAppt(List<Appointment> ApptList, List<Pet> PetList, List<Vet> VetList) // creates new appointments by linking existing Pet and Vet objects with user input
        {
            WriteLine("How many Appointments do you need to create? ");
            int apptCount = ValidateInt(); // variable to add corresponding number of appointments

            for (int z = 0; z < apptCount; z++) // loop to go through each addition of new Appt object
            {
                Pet? apptPet = null; // declares a nullable Pet reference variable
                Vet? apptVet = null; // declares a nullable Vet reference variable

                int apptID = ApptList.Max(a => a.ApptID) + 1; // adds one to the max existing apptID for next appointment

                WriteLine("Please enter the Appointment Date: "); // prompts the user to enter a date and time for the appointment
                DateTime apptDateTime = ValidateDate(); // goes to ValidateDate method to verify input

                WriteLine("Please enter the Pet for the appointment: ");
                DisplayPets(PetList); // displays a list of existing pets

                int petId = ValidateInt(); // assigns local scope int petId, held to match the list of shown pets in the foreach loop

                apptPet = FindPet(PetList, petId);

                WriteLine("Please enter the Vet for the Pet appointment: ");
                DisplayVets(VetList); // displays the list of existing Vets
                int empId = ValidateInt(); // assigns local scope int VetId, held to match the list of shown vets in the foreach loop

                apptVet = FindVet(VetList, empId);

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

        static void PopulateSampleData(List<Owner> OwnerList, List<Pet> PetList, List<Vet> VetList, List<Appointment> ApptList) // use .csv files to read in sample data
        {
            foreach (string line in File.ReadLines("owners.csv")) // populate owner sample data
            {
                var split = line.Split(',');
                string fn = split[0];
                string ln = split[1];
                string address = split[2];
                int ownerId = Convert.ToInt32(split[3]);

                Owner o = new Owner(fn, ln, address, ownerId);
                OwnerList.Add(o);
            }

            foreach (string line in File.ReadLines("vets.csv")) // populate vet sample data
            {
                var split = line.Split(',');
                string fn = split[0];
                string ln = split[1];
                string address = split[2];
                int empId = Convert.ToInt32(split[3]);

                Vet v = new Vet(fn, ln, address, empId);
                VetList.Add(v);
            }

            foreach (string line in File.ReadLines("pets.csv")) // populate pet sample data
            {
                var split = line.Split(',');
                string petName = split[0];

                string petSpecies = split[1];

                int petId = Convert.ToInt32(split[2]);

                int ownerId = Convert.ToInt32(split[3]);
                Owner petOwner = FindOwner(OwnerList, ownerId);

                Pet p = new Pet(petName, petSpecies, petId, petOwner); // creates new Pet object
                PetList.Add(p); // adds Pet object to existing list
            }

            foreach (string line in File.ReadLines("appointments.csv")) // populate appointment sample data
            {
                var split = line.Split(',');
                int apptID = Convert.ToInt32(split[0]);

                DateTime apptDateTime = Convert.ToDateTime(split[1]);

                int petId = Convert.ToInt32(split[2]);
                Pet apptPet = FindPet(PetList, petId);

                int empId = Convert.ToInt32(split[3]);
                Vet apptVet = FindVet(VetList, empId);

                string apptReason = split[4];

                Appointment a = new Appointment(apptID, apptDateTime, apptPet, apptVet, apptReason); // creates new sample appointment object
                ApptList.Add(a); // adds appointment object to existing list
            }
        }

        static Owner FindOwner(List<Owner> OwnerList, int ownerId) // found I was using a foreach loop often and made it a method
            // searches for an owner to reference pet object
        {
            Owner? petOwner = null;
            while (petOwner == null) // loops until petOwner has an object reference
            {
                foreach (Owner o in OwnerList) // loops through OwnerList
                {
                    if (o.OwnerId == ownerId) // if the owner's ID matches the user's entered ID
                    {
                        petOwner = o; // assigns the reference of the existing Owner object to petOwner.
                        break; // matching object found; no further searching required
                    }
                }
                if (petOwner == null)
                {
                    WriteLine("Enter a valid Owner ID please");
                    ownerId = ValidateInt();
                }
            }
            return petOwner; // returns the Owner ownerId
        }

        static Vet FindVet(List<Vet> VetList, int empId) // searches for vet id
        {
            Vet? foundVet = null;
             while (foundVet == null) // repeats until foundVet references an existing Vet object
            {
                foreach (Vet v in VetList) // loops through Vet objects in List
                {
                    if (v.EmpId == empId) // compares user input to existing v.EmpId
                    {
                        foundVet = v;
                        break; // matching object found; no further searching required
                    }
                }
                if (foundVet == null) // foundVet = v was not assigned in previous foreach loop, prompts user for data entry again
                {
                    WriteLine("Enter a valid Vet ID please");
                    empId = ValidateInt();
                }
             }
            return foundVet; // returns the Vet empId
        }

        static Pet FindPet(List<Pet> PetList, int petId) // searches for a pet id
        {
            Pet? foundPet = null;
            while (foundPet == null) // repeats until foundPet references an existing Pet object
            {
                foreach (Pet p in PetList) // loops through Pet objects in List
                {
                    if (p.PetId == petId) // compares user input to existing p.PetId or imported data
                    {
                        foundPet = p; // assigns looped matched referenced 'p' object to foundPet
                        break; // matching object found; no further searching required
                    }
                }
                if (foundPet == null) // if apptPet = p was not assigned in previous foreach loop, prompts user for data entry
                {
                    WriteLine("Enter a valid Pet ID please");
                    petId = ValidateInt();
                }
            }
            return foundPet; // returns the petId
        }
    }
}