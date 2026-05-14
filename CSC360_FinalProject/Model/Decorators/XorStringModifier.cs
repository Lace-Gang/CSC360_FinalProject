using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSC360_FinalProject.Model.Decorators
{
    internal class XorStringModifier : IStringModifier
    {
        private string m_encryptionCodeWord = "Encryption Code Word!";
        public string Encode(string value)
        {
            string modifiedData = "";

            //uses the excryptionCode and XOR encryption to encrypt/decrypt data
            for (int i = 0; i < value.Length; i++)
            {
                modifiedData += (char)(value[i] ^ m_encryptionCodeWord[i % m_encryptionCodeWord.Length]);
            }
            return modifiedData;
        }

        public string Decode(string value) //XOR encryption encrypts and decrypts identically
        {
            string modifiedData = "";

            //uses the excryptionCode and XOR encryption to encrypt/decrypt data
            for (int i = 0; i < value.Length; i++)
            {
                modifiedData += (char)(value[i] ^ m_encryptionCodeWord[i % m_encryptionCodeWord.Length]);
            }
            return modifiedData;
        }
    }
}
