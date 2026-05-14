using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSC360_FinalProject.Model.Decorators
{
    internal interface IStringModifier
    {
        public string Encode(string value);
        public string Decode(string value);
    }
}
