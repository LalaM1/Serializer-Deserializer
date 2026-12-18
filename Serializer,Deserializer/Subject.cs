using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serializer_Deserializer
{
    public class Subject
    {
        public string? Name { get; set; }
        public int Degree { get; set; }
        public int Lessons { get; set; }

        public override string ToString()
        {
            return $"Subject {Name}, Degree: {Degree}, Lessons: {Lessons}";
        }
    }
}
