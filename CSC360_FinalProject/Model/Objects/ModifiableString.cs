using CSC360_FinalProject.Model.Decorators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSC360_FinalProject.Model.Objects
{
    internal class ModifiableString
    {
        private string text;
        private List<IStringModifier> modifiers;

        //don't want modifiers to be changable. Would mess with decryption.
        public ModifiableString(string text, List<IStringModifier> modifiers) { this.text = text; this.modifiers = modifiers; }

        public string getText() { return text; }

        public void encrypt()
        {
            for(int i = 0; i < modifiers.Count; i++)
            {
                text = modifiers[i].Encode(text);
            }
        }


        public void decrypt()
        {
            for(int i = modifiers.Count - 1;  i >= 0; i--)  //has to be reverse order
            {
                text = modifiers[i].Decode(text);
            }
        }
    }
}
