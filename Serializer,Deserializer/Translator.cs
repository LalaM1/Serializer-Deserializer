using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serializer_Deserializer
{
    public class Translator
    {
        public Translator()
        {
            
        }
        public Translator(int id, string? fullname)
        {
            Id = id;
            Fullname = fullname;
        }

        public int Id { get; set; }
        public string? Fullname { get; set; }

        public List<Subject> Subjects { get; set; }=new List<Subject>();

        public override string ToString()
        {
            if (Subjects != null)
            {
                foreach (Subject subject in Subjects)
                {
                    Console.WriteLine(subject);
                }
            }

            return $"ID: {Id}, Fullname: {Fullname}";
        }
    }
}
