using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace _2312700_Lab3_C
{
    public class StudentManager
    {
        public delegate int SoSanh(object sv1, object sv2);
        public List<Student> dsSinhVien;
        private IStudentStorage storage;
        public string CurrentFileName { get; private set; }
        //public StudentManager() 
        //{ 
        //    dsSinhVien = new List<Student>();
        //    storage = null;
        //}

        //private IStudentStorage storage;

        public StudentManager(IStudentStorage storage = null)
        {
            this.storage = storage ?? new TextStudentStorage();
            dsSinhVien = new List<Student>();
            CurrentFileName = null;
        }


        private static IStudentStorage StorageForExtension(string filename)
        {
            string ext = Path.GetExtension(filename).ToLowerInvariant();
            switch (ext)
            {
                case ".txt": return new TextStudentStorage();
                case ".xml": return new XmlStudentStorage();
                case ".json": return new JsonStudentStorage();
                default: throw new NotSupportedException("Định dạng file không hỗ trợ: " + ext);
            }
        }


        public void DocTuFile(string filename)
        {
            if (!File.Exists(filename))
            {
                dsSinhVien = new List<Student>();
                CurrentFileName = filename; // lưu luôn tên
                return;
            }

            IStudentStorage st = StorageForExtension(filename);
            var read = st.Doc(filename);
            dsSinhVien = read ?? new List<Student>();

            this.storage = st;
            this.CurrentFileName = filename;   // nhớ file đang mở
        }

        private void GhiFileInternal(string filename)
        {
            if (dsSinhVien == null) dsSinhVien = new List<Student>();

            // Nếu danh sách rỗng, hỏi user trước khi ghi đè (tùy chọn)
            if (dsSinhVien.Count == 0)
            {
                // ném ngoại lệ hoặc báo, ở đây mình throw để caller xử lý/hiện message
                throw new InvalidOperationException("Danh sách sinh viên đang rỗng. Hủy thao tác lưu để tránh ghi đè file.");
            }
           // string fileToSave = filename ?? currentFile;
            IStudentStorage st = StorageForExtension(filename);
            st.Ghi(filename, dsSinhVien);
            this.CurrentFileName = filename;
        }

        public void GhiFile(string filename)
        {
            GhiFileInternal (filename);
        }
        public void GhiFile()
        {
            if (string.IsNullOrEmpty(CurrentFileName))
                throw new InvalidOperationException("Chưa có file nào được mở hoặc lưu!");
            GhiFile(CurrentFileName);
        }


        public Student this[int index]
        {
            get { return dsSinhVien[index]; }
            set { dsSinhVien[index] = value; }
        }

        public bool Them(Student sd)
        {
            foreach (Student s in dsSinhVien)
            {
                if(s.MSSV == sd.MSSV)
                {
                    System.Windows.Forms.MessageBox.Show("Mã sinh viên đã tồn tại!", "Thông báo",
                        System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                    return false;
                }

            }
            dsSinhVien.Add(sd);
            return true;
        }

        public Student Tim(object obj, SoSanh ss)
        {
            Student svresult = null;
            foreach (Student sv in dsSinhVien)
                if (ss(obj, sv) == 0)
                {
                    svresult = sv;
                    break;
                }
            return svresult;
        }

        // Sửa thông tin sinh viên thỏa điều kiện
        public bool Sua(Student svsua, object obj, SoSanh ss)
        {
            int i, count;
            bool kq = false;
            count = this.dsSinhVien.Count;
            for (i = 0; i < count; i++)
                if (ss(obj, this.dsSinhVien[i]) == 0)
                {
                    this.dsSinhVien[i] = svsua;
                    kq = true;
                    break;
                }
            return kq;
        }

        // Xóa sinh viên thỏa điều kiện
        public void Xoa(object obj, SoSanh ss)
        {
            for (int i = dsSinhVien.Count - 1; i >= 0; i--)
                if (ss(obj, dsSinhVien[i]) == 0)
                    this.dsSinhVien.RemoveAt(i);
        }



        //#region DocGhiFileTXT
        //// Đọc danh sách sinh viên từ file .txt
        //public void DocTuFile(string filename)
        //{
        //    string line;
        //    using (StreamReader sr = new StreamReader(new FileStream(filename, FileMode.Open)))
        //    {
        //        while ((line = sr.ReadLine()) != null)
        //        {
        //            if (string.IsNullOrWhiteSpace(line)) continue;
        //            string[] s = line.Split('\t');
        //            if (s.Length < 10) continue;

        //            Student sv = new Student();
        //            sv.MSSV = s[0];
        //            sv.HoTenLot = s[1];
        //            sv.Ten = s[2];
        //            sv.NgaySinh = DateTime.Parse(s[3]);
        //            sv.GioiTinh = s[4] == "1";
        //            sv.Lop = s[5];
        //            sv.CMND = s[6];
        //            sv.SDT = s[7];
        //            sv.DiaChi = s[8];

        //            if (s.Length > 9 && !string.IsNullOrWhiteSpace(s[9]))
        //            {
        //                string[] monhoc = s[9].Split(',');
        //                foreach (string m in monhoc)
        //                    sv.MonDangKy.Add(m.Trim());
        //            }

        //            this.Them(sv);
        //        }
        //    }
        //}

        //// Ghi danh sách sinh viên ra file .txt
        //public void GhiFile(string filename)
        //{
        //    using (StreamWriter sw = new StreamWriter(new FileStream(filename, FileMode.Create)))
        //    {
        //        foreach (Student sv in dsSinhVien)
        //        {
        //            string monhoc = string.Join(",", sv.MonDangKy);
        //            string line = string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}",
        //                sv.MSSV, sv.HoTenLot, sv.Ten, sv.NgaySinh.ToShortDateString(),
        //                sv.GioiTinh ? "1" : "0", sv.Lop, sv.CMND, sv.SDT, sv.DiaChi, monhoc);

        //            sw.WriteLine(line);
        //        }
        //    }
        //}

        //#endregion

    }
}

