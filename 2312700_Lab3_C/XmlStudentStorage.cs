using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace _2312700_Lab3_C
{
    public class XmlStudentStorage : IStudentStorage
    {
        public List<Student> Doc(string filename)
        {
            if (!File.Exists(filename)) return new List<Student>();
            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
            using (FileStream fs = new FileStream(filename, FileMode.Open))
            {
                return (List<Student>)serializer.Deserialize(fs);
            }
        }

        public void Ghi(string filename, List<Student> students)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
            using (FileStream fs = new FileStream(filename, FileMode.Create))
            {
                serializer.Serialize(fs, students);
            }
        }
    }
}
