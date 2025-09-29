using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace _2312700_Lab3_C
{
    public partial class frmChinh : Form
    {
        private StudentManager sdm;
        public frmChinh()
        {
            InitializeComponent();
        }

        private void frmChinh_Load(object sender, EventArgs e)
        {
            sdm = new StudentManager(new TextStudentStorage());
            sdm.DocTuFile("DanhSachSV.txt");
            LoadListView();
            
        }

        private void ThemSV(Student sd)
        {
            ListViewItem lvitem = new ListViewItem(sd.MSSV);
            lvitem.SubItems.Add(sd.HoTenLot);
            lvitem.SubItems.Add(sd.Ten);
            lvitem.SubItems.Add(sd.NgaySinh.ToShortDateString());
            lvitem.SubItems.Add(sd.GioiTinh ? "Nam" : "Nữ");
            lvitem.SubItems.Add(sd.Lop);
            lvitem.SubItems.Add(sd.CMND);
            lvitem.SubItems.Add(sd.SDT);
            lvitem.SubItems.Add(sd.DiaChi);
            string mdk = string.Join(", ", sd.MonDangKy);
            lvitem.SubItems.Add(mdk);


            this.lvSinhVien.Items.Add(lvitem);
        }

        private void LoadListView()
        {
            this.lvSinhVien.Items.Clear();
            foreach (Student sd in sdm.dsSinhVien)
            {
                ThemSV(sd);
            }
        }

        private Student GetStudent()
        {
            Student sd = new Student();
            bool gt = true;
            List<string> s = new List<string>();
            sd.MSSV = this.mtxtMSSV.Text;
            sd.HoTenLot = this.txtHoTenLot.Text;
            sd.Ten = this.txtTen.Text;
            sd.NgaySinh = this.dtpNgaySinh.Value;
            if (rdNu.Checked)
                gt = false;
            sd.GioiTinh = gt;
            sd.Lop = this.cboLop.Text;
            sd.CMND = this.mtxtCMND.Text;
            sd.SDT = this.mtxtSDT.Text;
            sd.DiaChi = this.txtDiaChi.Text;
            for (int i = 0; i < this.chklbMonHoc.Items.Count; i++)
                if (chklbMonHoc.GetItemChecked(i))
                    s.Add(chklbMonHoc.Items[i].ToString());
            sd.MonDangKy = s;
            return sd;
        }


        private Student GetStudentLV(ListViewItem lvitem)
        {
            Student sd = new Student();
            sd.MSSV = lvitem.SubItems[0].Text;
            sd.HoTenLot = lvitem.SubItems[1].Text;
            sd.Ten = lvitem.SubItems[2].Text;
            sd.NgaySinh = DateTime.Parse(lvitem.SubItems[3].Text);
            sd.GioiTinh = false;
            if (lvitem.SubItems[4].Text == "Nam")
                sd.GioiTinh = true;
            sd.Lop = lvitem.SubItems[5].Text;
            sd.CMND = lvitem.SubItems[6].Text;
            sd.SDT = lvitem.SubItems[7].Text;
            sd.DiaChi = lvitem.SubItems[8].Text;
            List<string> cn = new List<string>();
            string[] s = lvitem.SubItems[9].Text.Split(',');
            foreach (string t in s)
                cn.Add(t);
            sd.MonDangKy = cn;
            return sd;
        }

        private void ThietLapThongTin (Student sd)
        {
            this.mtxtMSSV.Text = sd.MSSV;
            this.txtHoTenLot.Text = sd.HoTenLot;
            this.txtTen.Text = sd.Ten;
            this.dtpNgaySinh.Value = sd.NgaySinh;
            if (sd.GioiTinh)
                this.rdNam.Checked = true;
            else this.rdNu.Checked = true;
            this.cboLop.Text = sd.Lop;
            this.mtxtCMND.Text = sd.CMND;
            this.mtxtSDT.Text = sd.SDT;
            this.txtDiaChi.Text = sd.DiaChi;
            for (int i = 0; i < this.chklbMonHoc.Items.Count; i++)
                this.chklbMonHoc.SetItemChecked(i, false);
            //foreach (string s in sd.MonDangKy)
            //{
            //    for(int i = 0; i < this.chklbMonHoc.Items.Count; i++) 
            //        if (s.CompareTo(this.chklbMonHoc.Items[i]) == 0)
            //            this.chklbMonHoc.SetItemChecked(i, true);
            //}
            foreach (string s in sd.MonDangKy)
            {
                for (int i = 0; i < this.chklbMonHoc.Items.Count; i++)
                {
                    if (string.Equals(s.Trim(), chklbMonHoc.Items[i].ToString().Trim(),
                                      StringComparison.OrdinalIgnoreCase))
                    {
                        this.chklbMonHoc.SetItemChecked(i, true);
                        break;
                    }
                }
            }
        }

        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            int count = this.lvSinhVien.SelectedItems.Count;
            if (count > 0)
            {
                ListViewItem lvitem = this.lvSinhVien.SelectedItems[0];
                Student sd = GetStudentLV(lvitem);
                ThietLapThongTin(sd);
            }
        }
        private void btnMacDinh_Click(object sender, EventArgs e)
        {
            this.mtxtMSSV.Text = "";
            this.txtHoTenLot.Text = "";
            this.txtTen.Text = "";
            this.dtpNgaySinh.Value = DateTime.Now;
            this.rdNam.Checked = true;
            this.cboLop.Text = this.cboLop.Items[0].ToString();
            this.mtxtCMND.Text = "";
            this.mtxtSDT.Text = "";
            this.txtDiaChi.Text = "";
            for(int i = 0; i < this.chklbMonHoc.Items.Count-1; i++) 
                this.chklbMonHoc.SetItemChecked(i, false);

        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn lưu danh sách sinh viên trước khi thoát?","Xác nhận",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Nếu đã có file hiện tại thì lưu luôn
                    sdm.GhiFile();

                    // Nếu chưa có file (currentFile null) thì hỏi chỗ lưu
                    // (giống Save As)
                }
                catch (InvalidOperationException)
                {
                    // Hỏi người dùng muốn lưu ở đâu
                    SaveFileDialog saveDlg = new SaveFileDialog
                    {
                        Filter = "Text file (*.txt)|*.txt|XML file (*.xml)|*.xml|JSON file (*.json)|*.json",
                        Title = "Lưu danh sách sinh viên"
                    };

                    if (saveDlg.ShowDialog() == DialogResult.OK)
                    {
                        sdm.GhiFile(saveDlg.FileName);
                    }
                }
                finally
                {
                    Application.Exit();
                }
            }
            else if (result == DialogResult.No)
            {
                Application.Exit();
            }
        }
            
        private int SoSanhTheoMa(object sd1, object sd2)
        {
            Student sd = sd2 as Student;
            return sd.MSSV.CompareTo(sd1);
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin()) return;
            //---------Cach1
            //Student sd = GetStudent();
            //Student kq = sdm.Tim(sd.MSSV, SoSanhTheoMa);
            //if (kq != null)
            //{
            //    MessageBox.Show("Mã số sinh viên đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
            //--------Cach2
            // Tạo MSSV tự động dựa trên lớp
            string mssvMoi = TaoMSSV(cboLop.Text);
            Student sd = GetStudent();
            sd.MSSV = mssvMoi;  // Gán MSSV mới

            if (sdm.Them(sd))
            { 
            LoadListView();
                // sdm.GhiFile("DanhSachSV.txt");
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin()) return;
            Student sd = GetStudent();
            bool kq;
            kq = sdm.Sua(sd, sd.MSSV, SoSanhTheoMa);
            if (kq) 
            { 
                this.LoadListView();
               // sdm.GhiFile("DanhSachSV.txt");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.CheckedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn ít nhất 1 sinh viên để xóa", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int count, i;
            ListViewItem lvitem;
            count = this.lvSinhVien.Items.Count - 1;
            for (i = count; i >= 0; i--)
            {
                lvitem = this.lvSinhVien.Items[i];
                if (lvitem.Checked)
                    sdm.Xoa(lvitem.SubItems[0].Text, SoSanhTheoMa);
            }
            this.LoadListView();
           // sdm.GhiFile("DanhSachSV.txt");
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmTimKiem frm = new frmTimKiem(sdm);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                this.lvSinhVien.Items.Clear();
                foreach (Student sd in frm.KetQua)
                {
                    ThemSV(sd);
                }
            }
        }

        private void xóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (chklbMonHoc.CheckedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn (check) ít nhất một môn để xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa các môn đã chọn không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Copy danh sách các môn đã check ra list tạm
                var monsToRemove = chklbMonHoc.CheckedItems.Cast<string>().ToList();

                // Xóa lần lượt
                foreach (var mon in monsToRemove)
                {
                    chklbMonHoc.Items.Remove(mon);


                    // --- (Tùy chọn) nếu muốn xóa môn này khỏi tất cả sinh viên trong danh sách:
                    foreach (var sv in sdm.dsSinhVien)
                    {
                        sv.MonDangKy.RemoveAll(m => string.Equals(m, mon, StringComparison.OrdinalIgnoreCase));
                    }
                    LoadListView();
                }
            }
        }

        private void thêmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string mon = ShowInputDialog("Nhập tên môn muốn thêm:", "Thêm môn");
            if (!string.IsNullOrWhiteSpace(mon))
            {
                if (!chklbMonHoc.Items.Contains(mon))
                    chklbMonHoc.Items.Add(mon);
                else
                    MessageBox.Show("Môn đã tồn tại!","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
        #region showinput
        private string ShowInputDialog(string text, string caption)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 150;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = caption;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.ShowInTaskbar = false;

                Label textLabel = new Label() { Left = 10, Top = 10, Text = text, AutoSize = true };
                TextBox textBox = new TextBox() { Left = 10, Top = 35, Width = 380 };

                Button okButton = new Button() { Text = "OK", Left = 230, Width = 75, Top = 70, DialogResult = DialogResult.OK };
                Button cancelButton = new Button() { Text = "Cancel", Left = 315, Width = 75, Top = 70, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(textBox);
                prompt.Controls.Add(okButton);
                prompt.Controls.Add(cancelButton);
                prompt.AcceptButton = okButton;
                prompt.CancelButton = cancelButton;

                var dr = prompt.ShowDialog(this);
                return dr == DialogResult.OK ? textBox.Text.Trim() : null;
            }
        }
        #endregion

        //#region kiemtrathongtin
        //private bool KiemTraThongTin()
        //{
        //    if (string.IsNullOrWhiteSpace(mtxtMSSV.Text) || mtxtMSSV.Text.Length != 7)
        //    {
        //        MessageBox.Show("Mã số sinh viên phải gồm 7 ký tự số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(txtHoTenLot.Text))
        //    {
        //        MessageBox.Show("Họ tên lót không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(txtTen.Text))
        //    {
        //        MessageBox.Show("Tên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    if (cboLop.SelectedIndex < 0)
        //    {
        //        MessageBox.Show("Vui lòng chọn lớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(mtxtCMND.Text))
        //    {
        //        MessageBox.Show("CMND không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    string sdt = mtxtSDT.Text.Replace("-", "").Replace(" ", "").Trim();

        //    if (sdt.Length != 10 || !long.TryParse(sdt, out _))
        //    {
        //        MessageBox.Show("Số điện thoại phải gồm 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
        //    {
        //        MessageBox.Show("Địa chỉ không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    if (chklbMonHoc.CheckedItems.Count == 0)
        //    {
        //        MessageBox.Show("Vui lòng chọn ít nhất một môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    return true;
        //}

        //#endregion

        private void hiểnThịLạiDanhSáchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadListView();
        }


        #region chucnangbosung1
        private int LayNamNhapHoc(string lop)
        {
            // Ví dụ: CTK43 => 2021, CTK44 => 2022
            if (lop.StartsWith("CTK"))
            {
                string soKhoa = new string(lop.Where(char.IsDigit).ToArray());
                if (int.TryParse(soKhoa, out int khoa))
                {
                    return 2000 + khoa - 24;
                }
                else
                {
                    MessageBox.Show("Không xác định được khóa từ tên lớp!","Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return DateTime.Now.Year;
                }
            }
            return DateTime.Now.Year; // fallback
        }

        private string TaoMSSV(string lop)
        {
            int namNhapHoc = LayNamNhapHoc(lop);
            string AA = (namNhapHoc % 100).ToString("D2");
            string BB = "10";

            // Tìm số CCC chưa dùng
            int ccc = 1;
            string mssv;
            do
            {
                mssv = $"{AA}{BB}{ccc:D3}";
                ccc++;
            } while (sdm.dsSinhVien.Any(sv => sv.MSSV == mssv));

            return mssv;
        }

        #endregion


        #region KiemTraThongTin - chức năng 1
        private bool KiemTraThongTin()
        {
            if (string.IsNullOrWhiteSpace(cboLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp!","Lỗi",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTenLot.Text))
            {
                MessageBox.Show("Họ tên lót không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Tên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cboLop.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn lớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(mtxtCMND.Text))
            {
                MessageBox.Show("CMND không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string sdt = mtxtSDT.Text.Replace("-", "").Replace(" ", "").Trim();

            if (sdt.Length != 10 || !long.TryParse(sdt, out _))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Địa chỉ không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (chklbMonHoc.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        #endregion

        #region chucnangbosung2
        private void fileTXTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sdm.DocTuFile("DanhSachSV.txt");
            LoadListView();
            UpdateCurrentFileLabel();
        }

        private void fileXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sdm.DocTuFile("DanhSachSV.xml");
            LoadListView();
            UpdateCurrentFileLabel();
        }

        private void fileJSONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sdm.DocTuFile("DanhSachSV.json");
            LoadListView();
            UpdateCurrentFileLabel();
        }

        private void UpdateCurrentFileLabel()
        {
            if (string.IsNullOrEmpty(sdm.CurrentFileName))
            {
                lbCurrentFile.Text = "Chưa mở file nào";
                this.Text = "Quản lý sinh viên";
            }
            else
            {
                lbCurrentFile.Text = "Đang làm việc với: " + sdm.CurrentFileName;
                this.Text = "Quản lý sinh viên - " + Path.GetFileName(sdm.CurrentFileName);
            }
        }


        private void mởFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void lưuFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(sdm.CurrentFileName))
            {
                try
                {
                    sdm.GhiFile(); // lưu vào file hiện tại
                    UpdateCurrentFileLabel();
                    MessageBox.Show("Lưu thành công vào: " + sdm.CurrentFileName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (InvalidOperationException invEx)
                {
                    // Ví dụ: danh sách rỗng
                    MessageBox.Show(invEx.Message, "Không lưu được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }
            // Nếu chưa có file hiện tại -> hành xử như "Save As"
            using (SaveFileDialog saveDlg = new SaveFileDialog())
            {
                saveDlg.Filter = "Text|*.txt|XML|*.xml|JSON|*.json";
                saveDlg.AddExtension = true;
                saveDlg.FileName = "DanhSachSinhVien";
                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        sdm.GhiFile(saveDlg.FileName); // Save As: có thể chọn định dạng mới
                        UpdateCurrentFileLabel();
                        MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }



        #endregion

        #region chucnangbosung3
        #endregion

        private void tìmKiếmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (frmTimKiemNangCao frm = new frmTimKiemNangCao(sdm.dsSinhVien)) // truyền dsGoc vào form
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    lvSinhVien.Items.Clear();
                    foreach (var sv in frm.KetQuaTimKiem)
                    {
                        ThemSV(sv);
                    }
                }
            }

        }
    }
}

