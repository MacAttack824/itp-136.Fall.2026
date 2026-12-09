using System;
using System.Collections.Generic;
using System.Text;

namespace ITP._136.FinalProject
{
    public class Pet
    {
        public Pet(string petName, string petSpecies, int petId, Owner petOwner)
        {
            
            PetName = petName;
            PetSpecies = petSpecies;
            PetOwner = petOwner;
            PetId = petId;
        }


        public string PetName { get; set; }
        public string PetSpecies { get; set; }
        public Owner PetOwner { get; set; }
        public int PetId { get; set; }

    }
}
