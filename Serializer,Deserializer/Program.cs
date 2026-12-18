using System.Diagnostics;
using System.Text.Json;
using System.Xml.Serialization;

namespace Serializer_Deserializer
{
    class Program
    {
        #region Json
        public static void SerializeJson(TranslatorList translatorList)
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;
            /*yuxaridaki setr json faylindaki melumatlarin seliqeli gorunmesi ucundur*/
            var json=JsonSerializer.Serialize(translatorList, options);
            File.WriteAllText("TranslatorList.json", json);
        }

        public static TranslatorList DeserializeJson() {
            var json = File.ReadAllText("TranslatorList.json");
            TranslatorList translatorList = JsonSerializer.Deserialize<TranslatorList>(json);
            return translatorList;
        }
        #endregion


      #region XML
       public static void SerializeXML(TranslatorList translatorList)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(TranslatorList));

            using (FileStream fileStream = new FileStream("translatorList.xml", FileMode.Create, FileAccess.Write))
            {
                xmlSerializer.Serialize(fileStream, translatorList);
            }
        }
        

        public static TranslatorList DeserializeXML()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(TranslatorList));

            TranslatorList translatorList;
            using (FileStream fileStream = new FileStream("translatorList.xml", FileMode.Open, FileAccess.Read))
            {
                translatorList = (TranslatorList)xmlSerializer.Deserialize(fileStream);
            }

            return translatorList;
        }        

        #endregion

        static void Main(string[] args)
        {
            //TranslatorList translatorList = new TranslatorList()
            //{
            //    Name = "Dernegul Filiali",
            //    Location = "Koroglu Rehimov 70",
            //    Translators = new List<Translator>()
            //    {
            //        new Translator(105,"Leyla Veliyeva")
            //        {
            //            Subjects= new List<Subject>() {
            //                new Subject() {Name="C#", Degree=4, Lessons=20},
            //                new Subject() {Name="Math", Degree=21, Lessons=10}
            //            }
            //        },
            //        new Translator(503,"Ayxan Haciyev")
            //        {
            //            Subjects= new List<Subject>() {
            //                new Subject() {Name="Chemistry", Degree=12, Lessons=18},
            //                new Subject() {Name="Biology", Degree=23, Lessons=40},
            //                new Subject() {Name="Physics", Degree=18, Lessons=27}
            //            }
            //        }

            //    }
            //};

            //Console.WriteLine(translatorList);

            //SerializeXML(translatorList);

            //var translatorList = DeserializeXML();
            //Console.WriteLine(translatorList);



            //SerializeJson(translatorList);

            var translatorList = DeserializeJson();
            Console.WriteLine(translatorList);

        }
    }
}
