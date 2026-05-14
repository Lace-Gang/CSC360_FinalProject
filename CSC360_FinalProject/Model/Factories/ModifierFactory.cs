
using CSC360_FinalProject.Model.Decorators;


namespace CSC360_FinalProject.Model.Factories
{
    internal class ModifierFactory
    {
        public IStringModifier createModifier(string modifierType)
        {
            modifierType = modifierType.ToLower();

            switch (modifierType)
            {
                case "xor":
                    return new XorStringModifier();
                    break;
                
                default:
                    Console.WriteLine("No type of modifier called " + modifierType);
                    break;
            }

            return null;
        }
    }
}
