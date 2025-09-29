using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312700_Lab3_C
{
    public class TextStudentStorage : IStudentStorage
    {
        public List<Student> Doc(string filename)
        {
            var students = new List<Student>();
            if (!File.Exists(filename)) return students;

            foreach (var line in File.ReadAllLines(filename))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] s = line.Split('\t');
                if (s.Length < 10) continue;

                Student sv = new Student
                {
                    MSSV = s[0],
                    HoTenLot = s[1],
                    Ten = s[2],
                    NgaySinh = DateTime.Parse(s[3]),
                    GioiTinh = s[4] == "1",
                    Lop = s[5],
                    CMND = s[6],
                    SDT = s[7],
                    DiaChi = s[8]
                };

                if (!string.IsNullOrWhiteSpace(s[9]))
                {
                    string[] monhoc = s[9].Split(',');
                    foreach (string m in monhoc)
                        sv.MonDangKy.Add(m.Trim());
                }

                // Thêm sinh viên vào list
                students.Add(sv);
            }
            return students;
        }

        public void Ghi(string filename, List<Student> students)
        {
            using (StreamWriter sw = new StreamWriter(new FileStream(filename, FileMode.Create)))
            {
                foreach (Student sv in students)
                {
                    string monhoc = string.Join(",", sv.MonDangKy);
                    string line = string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}",
                        sv.MSSV, sv.HoTenLot, sv.Ten, sv.NgaySinh.ToShortDateString(),
                        sv.GioiTinh ? "1" : "0", sv.Lop, sv.CMND, sv.SDT, sv.DiaChi, monhoc);

                    sw.WriteLine(line);
                }
            }
        }
    }
}
