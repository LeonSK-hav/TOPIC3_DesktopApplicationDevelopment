using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312700_Lab3_C
{
    public class JsonStudentStorage : IStudentStorage
    {
        public List<Student> Doc(string filename)
        {
            if (!File.Exists(filename)) return new List<Student>();
            string json = File.ReadAllText(filename);
            return JsonConvert.DeserializeObject<List<Student>>(json);
        }

        public void Ghi(string filename, List<Student> students)
        {
            string json = JsonConvert.SerializeObject(students, Formatting.Indented);
            File.WriteAllText(filename, json);
        }
    }
}
