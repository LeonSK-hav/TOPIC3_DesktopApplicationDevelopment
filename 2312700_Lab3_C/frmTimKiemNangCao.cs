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
    public partial class frmTimKiemNangCao : Form
    {
        public List<Student> KetQuaTimKiem { get; private set; }
        private List<Student> dsGoc;
        public frmTimKiemNangCao(List<Student> danhSach)
        {
            InitializeComponent();
            dsGoc = danhSach; // nếu null thì tạo list rỗng
        }

        private void btnTimKiemNC_Click(object sender, EventArgs e)
        {
     //       var ketQua = sdm.dsSinhVien.Where(sv =>
     //    // MSSV
     //    (string.IsNullOrWhiteSpace(mtxtMSSV.Text) ||
     //     sv.MSSV.ToLower().Contains(mtxtMSSV.Text.Trim().ToLower()))

     //    // Họ lót
     //    && (string.IsNullOrWhiteSpace(txtHoTenLot.Text) ||
     //        sv.HoTenLot.ToLower().Contains(txtHoTenLot.Text.Trim().ToLower()))

     //    // Tên
     //    && (string.IsNullOrWhiteSpace(txtTen.Text) ||
     //        sv.Ten.ToLower().Contains(txtTen.Text.Trim().ToLower()))

     //    // Lớp (so sánh tuyệt đối)
     //    && (string.IsNullOrWhiteSpace(cboLop.Text) ||
     //        sv.Lop.Equals(cboLop.Text.Trim(), StringComparison.OrdinalIgnoreCase))

     //     // Giới tính
     //     && ((!rdNam.Checked && !rdNu.Checked)          // nếu chưa chọn gì thì bỏ qua
     //   || (rdNam.Checked && sv.GioiTinh == true)  // nếu chọn Nam thì lọc Nam
     //   || (rdNu.Checked && sv.GioiTinh == false))
     //).ToList();

     //       // Clear listview ở frmChinh và đổ lại kết quả
     //       if (this.Owner is frmChinh frm)
     //       {
     //           frm.lvSinhVien.Items.Clear();
     //           foreach (var sv in ketQua)
     //           {
     //               frm.ThemSV(sv);
     //           }
     //       }
        }

        private void btnHuyTimKiem_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; 
            this.Close();
        }
    }
}
