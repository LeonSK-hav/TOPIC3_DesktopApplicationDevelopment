//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Xml.Serialization;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;

//namespace _2312700_Lab3_C
//{
//    internal class StudentFileHelper
//    {
//        // TXT
//        public static void SaveToText(string path, List<Student> students)
//        {
//            using (StreamWriter sw = new StreamWriter(path))
//            {
//                foreach (var sv in students)
//                {
//                    string line = $"{sv.MSSV}|{sv.HoTenLot}|{sv.Ten}|{sv.NgaySinh:dd/MM/yyyy}|{sv.Lop}|{sv.GioiTinh}|{sv.CMND}|{sv.SDT}|{sv.DiaChi}|{string.Join(",", sv.MonDangKy)}";
//                    sw.WriteLine(line);
//                }
//            }
//        }

//        public static List<Student> LoadFromText(string path)
//        {
//            var list = new List<Student>();
//            if (!File.Exists(path)) return list;

//            foreach (var line in File.ReadAllLines(path))
//            {
//                var parts = line.Split('|');
//                if (parts.Length >= 10)
//                {
//                    var sv = new Student
//                    {
//                        MSSV = parts[0],
//                        HoTenLot = parts[1],
//                        Ten = parts[2],
//                        NgaySinh = DateTime.Parse(parts[3]),
//                        Lop = parts[4],
//                        GioiTinh = bool.Parse(parts[5]),
//                        CMND = parts[6],
//                        SDT = parts[7],
//                        DiaChi = parts[8],
//                        MonDangKy = new List<string>(parts[9].Split(',', StringSplitOptions.RemoveEmptyEntries))
//                    };
//                    list.Add(sv);
//                }
//            }
//            return list;
//        }

//        // JSON
//        public static void SaveToJson(string path, List<Student> students)
//        {
//            File.WriteAllText(path, JsonSerializer.Serialize(students));
//        }

//        public static List<Student> LoadFromJson(string path)
//        {
//            if (!File.Exists(path)) return new List<Student>();
//            return JsonSerializer.Deserialize<List<Student>>(File.ReadAllText(path));
//        }

//        // XML
//        public static void SaveToXml(string path, List<Student> students)
//        {
//            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
//            using FileStream fs = new FileStream(path, FileMode.Create);
//            serializer.Serialize(fs, students);
//        }

//        public static List<Student> LoadFromXml(string path)
//        {
//            if (!File.Exists(path)) return new List<Student>();
//            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
//            using FileStream fs = new FileStream(path, FileMode.Open);
//            return (List<Student>)serializer.Deserialize(fs);
//        }
//    }
//}
