using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312700_Lab3_C
{
    public partial class frmTimKiem : Form
    {
        private StudentManager sdm;
        public List<Student> KetQua {  get; private set; }
        public frmTimKiem(StudentManager sdm)
        {
            InitializeComponent();
            this.sdm = sdm;
            KetQua = new List<Student>();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtThongTin.Text.Trim().ToLower();
            KetQua.Clear();
            if (rbTen.Checked)
            {
                foreach (Student sd in sdm.dsSinhVien)
                    if (sd.Ten.ToLower().Contains(keyword))
                        KetQua.Add(sd);
            }
            else if (rbLop.Checked)
            {
                foreach (Student sd in sdm.dsSinhVien)
                    if (sd.Lop.ToLower().Contains(keyword))
                        KetQua.Add(sd);
            }
            else if (rdMSSV.Checked)
            {
                foreach (Student sd in sdm.dsSinhVien)
                    if (sd.MSSV.ToLower().Contains(keyword))
                        KetQua.Add(sd);
            }

            if (KetQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sinh viên nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

       

        
    }
}
