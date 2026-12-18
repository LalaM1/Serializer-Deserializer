using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serializer_Deserializer
{
    public class TranslatorList
    {
        public string? Name { get; set; }
        public string? Location { get; set; }

        public List<Translator> Translators { get; set; } = new List<Translator>();

        public override string ToString()
        {
            if (Translators != null) {
                foreach (var t in Translators)
                {
                    Console.WriteLine(t);
                    Console.WriteLine("____________________________________________________________________________________");
                }
            }
            return $"Translator list Name: {Name}, Location: {Location}";
        }

    }
}
