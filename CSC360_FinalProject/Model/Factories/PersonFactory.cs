using CSC360_FinalProject.Model.Objects.People;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSC360_FinalProject.Model.Factories
{
    internal class PersonFactory
    {
        public IPerson createPerson(string personType)
        {
            personType = personType.ToLower();

            switch (personType)
            {
                case "programmer":
                    return new Programmer();
                    break;
                case "spy":
                    return new Spy();
                    break;
                case "caretaker":
                    return new Caretaker();
                    break;
                default:
                    Console.WriteLine("No type of person called " + personType);
                    break;
            }

            return null;
        }
    }
}
