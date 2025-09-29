using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312700_Lab3
{
    public class StudentInfo
    {
        public string MSSV {  get; set; }
        public string Hoten { get; set; }
        public int Tuoi { get; set; }
        public double Diem {  get; set; }
        public bool TonGiao { get; set; }

        public StudentInfo (string mSSV, string hoten, int tuoi, double diem, bool tonGiao)
        {
            MSSV = mSSV;
            Hoten = hoten;
            Tuoi = tuoi;
            Diem = diem;
            TonGiao = tonGiao;
        }
    }
}
