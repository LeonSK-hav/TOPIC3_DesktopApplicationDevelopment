using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312700_Lab3_C
{
    public class Student
    {
        public string MSSV { get; set; }
        public string HoTenLot { get; set; }
        public string Ten { get; set; }
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string Lop { get; set; }
        public string CMND { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public List<string> MonDangKy { get; set; }


        public Student()
        {
            MonDangKy = new List<string>();
        }
        public Student(string mSSV, string hoTenLot, string ten, DateTime ngaySinh, bool gioiTinh, string lop, string cMND, string sDT, string diaChi, List<string> monDangKy)
        {
            MSSV = mSSV;
            HoTenLot = hoTenLot;
            Ten = ten;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            Lop = lop;
            CMND = cMND;
            SDT = sDT;
            DiaChi = diaChi;
            MonDangKy = monDangKy;
        }
    }
}
