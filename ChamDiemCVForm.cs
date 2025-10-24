using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace CVManager
{
    public partial class ChamDiemCVForm : Form
    {
        private string connectionString = @"Data Source=DESKTOP-BKDURLB\MSSQLSERVER01;Initial Catalog=CVManager;Integrated Security=True";
        private int cvId;
        private string role;
        private string userName;
        private bool isReadOnly = false;


        public ChamDiemCVForm(int cvId, string role, string userName, bool isReadOnly = false)
    {
        InitializeComponent();
        this.cvId = cvId;
        this.role = role;
        this.userName = userName;
        this.isReadOnly = isReadOnly;
        this.WindowState = FormWindowState.Maximized;
        }

        private void ChamDiemCVForm_Load(object sender, EventArgs e)
        {
            void AddComboOptions(ComboBox cb)
            {
                cb.Items.Clear();
                cb.Items.Add("Đạt");
                cb.Items.Add("Không đạt");
                cb.SelectedIndex = 1;
            }

            if (role == "hr-chuyenmon")
            {
                // Hiện các mục chuyên môn
                cbTrinhBay.Visible = true;
                cbMucTieu.Visible = true;
                cbHocVan.Visible = true;
                cbChungChi.Visible = true;
                txtNhanXetChuyenMon.Visible = true;
                btnSaveScore.Visible = true;
                lbltenHrChuyenMon.Text = "Người chấm hiện tại: " + userName;
                lbltenHrChuyenMon.Visible = true;
                lblDiemChuyenMon.Visible= true;

                AddComboOptions(cbTrinhBay);
                AddComboOptions(cbMucTieu);
                AddComboOptions(cbHocVan);
                AddComboOptions(cbChungChi);


                // Gán sự kiện để cập nhật điểm khi người dùng chọn
                cbTrinhBay.SelectedIndexChanged += ComboChuyenMon_Changed;
                cbMucTieu.SelectedIndexChanged += ComboChuyenMon_Changed;
                cbHocVan.SelectedIndexChanged += ComboChuyenMon_Changed;
                cbChungChi.SelectedIndexChanged += ComboChuyenMon_Changed;

                // Ẩn các mục kỹ thuật
                cbKyNang.Visible = false;
                cbKinhNghiem.Visible = false;
                cbDuAn.Visible = false;
                txtNhanXetKyThuat.Visible = false;
                button1.Visible = false;
                label6.Visible = false;
                label7.Visible = false;
                label8.Visible = false;
                lbltenHrKyThuat.Visible = false;
                label13.Visible = false;
                lbltenNguoiChamKyThuatTruoc.Visible = false;
                lblDiemKyThuat.Visible=false;
                lblTongDiem.Visible = false;
                label10.Visible = false;

            }
            else if (role == "hr-kythuat")
            {
                // Hiện các mục kỹ thuật
                cbKyNang.Visible = true;
                cbKyNang.Location = new Point(204, 173); // vị trí bên trái
                cbKinhNghiem.Visible = true;
                cbKinhNghiem.Location = new Point(204, 258);
                cbDuAn.Visible = true;
                cbDuAn.Location = new Point(204, 336);

                txtNhanXetKyThuat.Visible = true;
                txtNhanXetKyThuat.Location = new Point(412, 205);

                button1.Visible = true;
                button1.Location = new Point(486, 482);

                lbltenHrKyThuat.Text = "Người chấm hiện tại: " + userName;
                lbltenHrKyThuat.Visible = true;
                lbltenHrKyThuat.Location = new Point(409, 113);
                lblDiemKyThuat.Visible= true;
                lblDiemKyThuat.Location = new Point(214, 494);

                // Đặt label kỹ thuật bên trái
                label6.Location = new Point(68, 181); // Label "Kỹ năng"
                label7.Location = new Point(70, 266); // Label "Kinh nghiệm"
                label8.Location = new Point(73, 344); // Label "Dự án"
                label13.Location = new Point(143, 36);
                label10.Location = new Point(412, 173);
                lbltenNguoiChamKyThuatTruoc.Location = new Point(147, 113);

                AddComboOptions(cbKyNang);
                AddComboOptions(cbKinhNghiem);
                AddComboOptions(cbDuAn);

                cbKyNang.SelectedIndexChanged += ComboKyThuat_Changed;
                cbKinhNghiem.SelectedIndexChanged += ComboKyThuat_Changed;
                cbDuAn.SelectedIndexChanged += ComboKyThuat_Changed;


                // Ẩn các mục chuyên môn
                cbTrinhBay.Visible = false;
                cbMucTieu.Visible = false;
                cbHocVan.Visible = false;
                cbChungChi.Visible = false;
                txtNhanXetChuyenMon.Visible = false;
                btnSaveScore.Visible = false;
                label1.Visible = false;
                label2.Visible = false;
                label3.Visible = false;
                label4.Visible = false;
                label5.Visible = false;
                lbltenHrChuyenMon.Visible = false;
                lbltenNguoiChamChuyenMonTruoc.Visible = false;
                lblTongDiem.Visible = false;
                label9.Visible = false;
            }
            else if (role == "admin")
            {

                AddComboOptions(cbTrinhBay);
                AddComboOptions(cbMucTieu);
                AddComboOptions(cbHocVan);
                AddComboOptions(cbChungChi);


                // Gán sự kiện để cập nhật điểm khi người dùng chọn
                cbTrinhBay.SelectedIndexChanged += ComboChuyenMon_Changed;
                cbMucTieu.SelectedIndexChanged += ComboChuyenMon_Changed;
                cbHocVan.SelectedIndexChanged += ComboChuyenMon_Changed;
                cbChungChi.SelectedIndexChanged += ComboChuyenMon_Changed;

                AddComboOptions(cbKyNang);
                AddComboOptions(cbKinhNghiem);
                AddComboOptions(cbDuAn);

                cbKyNang.SelectedIndexChanged += ComboKyThuat_Changed;
                cbKinhNghiem.SelectedIndexChanged += ComboKyThuat_Changed;
                cbDuAn.SelectedIndexChanged += ComboKyThuat_Changed;  

            }




            // 👇 Load dữ liệu điểm đã lưu (nếu có)
            LoadDiemVaNhanXet();


        }

        private string GetDatKhongDat(object value, int mucDat)
        {
            if (value == DBNull.Value)
                return "Không đạt";
            return Convert.ToInt32(value) == mucDat ? "Đạt" : "Không đạt";
        }

        private void ComboChuyenMon_Changed(object sender, EventArgs e)
        {
            int diemTrinhBay = GetDiemFromCombo(cbTrinhBay, 10);
            int diemMucTieu = GetDiemFromCombo(cbMucTieu, 15);
            int diemHocVan = GetDiemFromCombo(cbHocVan, 15);
            int diemChungChi = GetDiemFromCombo(cbChungChi, 15);

            int tongDiemChuyenMon = diemTrinhBay + diemMucTieu + diemHocVan + diemChungChi;
            lblDiemChuyenMon.Text = "Điểm chuyên môn: " + tongDiemChuyenMon;
        }

        private void ComboKyThuat_Changed(object sender, EventArgs e)
        {
            int diemKyNang = GetDiemFromCombo(cbKyNang, 15);
            int diemKinhNghiem = GetDiemFromCombo(cbKinhNghiem, 15);
            int diemDuAn = GetDiemFromCombo(cbDuAn, 15);

            int tongDiemKyThuat = diemKyNang + diemKinhNghiem + diemDuAn;
            lblDiemKyThuat.Text = "Điểm kỹ thuật: " + tongDiemKyThuat;
        }


        private int GetDiemFromCombo(ComboBox combo, int diemToiDa)
        {
            if (combo.SelectedItem == null)
                return 0;

            return combo.SelectedItem.ToString() == "Đạt" ? diemToiDa : 0;
        }

        private void CapNhatTongDiem()
        {
            int tongChuyenMon = GetDiemFromCombo(cbTrinhBay, 10) + GetDiemFromCombo(cbMucTieu, 15)
                              + GetDiemFromCombo(cbHocVan, 15) + GetDiemFromCombo(cbChungChi, 15);

            int tongKyThuat = GetDiemFromCombo(cbKyNang, 15) + GetDiemFromCombo(cbKinhNghiem, 15)
                            + GetDiemFromCombo(cbDuAn, 15);

            int tongDiem = tongChuyenMon + tongKyThuat;
            lblTongDiem.Text = "Tổng điểm: " + tongDiem;
        }


        private void LoadDiemVaNhanXet()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM CVs WHERE ID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", cvId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // ✅ HR Chuyên môn hoặc Admin
                        if (role == "hr-chuyenmon" || role == "admin")
                        {
                            cbTrinhBay.SelectedItem = GetDatKhongDat(reader["DiemTrinhBay"], 10);
                            cbMucTieu.SelectedItem = GetDatKhongDat(reader["DiemMucTieu"], 15);
                            cbHocVan.SelectedItem = GetDatKhongDat(reader["DiemHocVan"], 15);
                            cbChungChi.SelectedItem = GetDatKhongDat(reader["DiemChungChi"], 15);

                            txtNhanXetChuyenMon.Text = reader["NhanXetChuyenMon"]?.ToString();

                            if (!Convert.IsDBNull(reader["NguoiChamChuyenMon"]))
                            {
                                lbltenNguoiChamChuyenMonTruoc.Text = "Người chấm trước: " + reader["NguoiChamChuyenMon"].ToString();
                                lbltenNguoiChamChuyenMonTruoc.Visible = true;
                            }
                        }

                        // ✅ HR Kỹ thuật hoặc Admin
                        if (role == "hr-kythuat" || role == "admin")
                        {
                            cbKyNang.SelectedItem = GetDatKhongDat(reader["DiemKyNang"], 15);
                            cbKinhNghiem.SelectedItem = GetDatKhongDat(reader["DiemKinhNghiem"], 15);
                            cbDuAn.SelectedItem = GetDatKhongDat(reader["DiemDuAn"], 15);

                            txtNhanXetKyThuat.Text = reader["NhanXetKyThuat"]?.ToString();

                            if (!Convert.IsDBNull(reader["NguoiChamKyThuat"]))
                            {
                                lbltenNguoiChamKyThuatTruoc.Text = "Người chấm trước: " + reader["NguoiChamKyThuat"].ToString();
                                lbltenNguoiChamKyThuatTruoc.Visible = true;
                            }
                        }

                        // ✅ Admin chỉ được xem, không chỉnh sửa
                        if (role == "admin")
                        {

                            cbTrinhBay.Enabled = false;
                            cbMucTieu.Enabled = false;
                            cbHocVan.Enabled = false;
                            cbChungChi.Enabled = false;

                            cbKyNang.Enabled = false;
                            cbKinhNghiem.Enabled = false;
                            cbDuAn.Enabled = false;

                            txtNhanXetChuyenMon.Enabled = false;
                            txtNhanXetKyThuat.Enabled = false;

                            btnSaveScore.Visible = false;
                            button1.Visible = false;

                            lbltenHrChuyenMon.Visible = false;
                            lbltenHrKyThuat.Visible = false;

                            ComboChuyenMon_Changed(null, null);
                            ComboKyThuat_Changed(null, null);
                            CapNhatTongDiem();

                            lblDiemChuyenMon.Visible = true;
                            lblDiemKyThuat.Visible = true;
                            lblTongDiem.Visible = true;
                            lblTongDiem.Text = "Tổng điểm: " + GetTongDiem();

                        }
                    }
                }
            }
        }

        private int GetTongDiem()
        {
            int tongChuyenMon = GetDiemFromCombo(cbTrinhBay, 10)
                              + GetDiemFromCombo(cbMucTieu, 15)
                              + GetDiemFromCombo(cbHocVan, 15)
                              + GetDiemFromCombo(cbChungChi, 15);

            int tongKyThuat = GetDiemFromCombo(cbKyNang, 15)
                            + GetDiemFromCombo(cbKinhNghiem, 15)
                            + GetDiemFromCombo(cbDuAn, 15);

            return tongChuyenMon + tongKyThuat;
        }

        private void btnSaveScore_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (role == "hr-chuyenmon")
                {
                    int diemTrinhBay = cbTrinhBay.SelectedItem?.ToString() == "Đạt" ? 10 : 0;
                    int diemMucTieu = cbMucTieu.SelectedItem?.ToString() == "Đạt" ? 15 : 0;
                    int diemHocVan = cbHocVan.SelectedItem?.ToString() == "Đạt" ? 15 : 0;
                    int diemChungChi = cbChungChi.SelectedItem?.ToString() == "Đạt" ? 15 : 0;
                    int tongDiem = diemTrinhBay + diemMucTieu + diemHocVan + diemChungChi;

                    cmd.CommandText = @"UPDATE CVs 
                SET DiemTrinhBay = @TrinhBay,
                    DiemMucTieu = @MucTieu,
                    DiemHocVan = @HocVan,
                    DiemChungChi = @ChungChi,
                    DiemChuyenMon = @TongDiem,
                    NhanXetChuyenMon = @NhanXet,
                    NguoiChamChuyenMon = @NguoiCham,
                    Notification = N'Đang chấm'
                WHERE ID = @ID";

                    cmd.Parameters.AddWithValue("@TrinhBay", diemTrinhBay);
                    cmd.Parameters.AddWithValue("@MucTieu", diemMucTieu);
                    cmd.Parameters.AddWithValue("@HocVan", diemHocVan);
                    cmd.Parameters.AddWithValue("@ChungChi", diemChungChi);
                    cmd.Parameters.AddWithValue("@TongDiem", tongDiem);
                    cmd.Parameters.AddWithValue("@NhanXet", txtNhanXetChuyenMon.Text);
                    cmd.Parameters.AddWithValue("@NguoiCham", userName);
                    cmd.Parameters.AddWithValue("@ID", cvId);
                }

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Người chấm: " + userName);
                    MessageBox.Show("Lưu điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không lưu được điểm. Vui lòng kiểm tra lại ID CV!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (role == "hr-kythuat")
                {
                    int diemKyNang = cbKyNang.SelectedItem?.ToString() == "Đạt" ? 15 : 0;
                    int diemKinhNghiem = cbKinhNghiem.SelectedItem?.ToString() == "Đạt" ? 15 : 0;
                    int diemDuAn = cbDuAn.SelectedItem?.ToString() == "Đạt" ? 15 : 0;
                    int tongDiem = diemKyNang + diemKinhNghiem + diemDuAn;

                    cmd.CommandText = @"UPDATE CVs 
                SET DiemKyNang = @KyNang,
                    DiemKinhNghiem = @KinhNghiem,
                    DiemDuAn = @DuAn,
                    DiemKyThuat = @TongDiem,
                    NhanXetKyThuat = @NhanXet,
                    NguoiChamKyThuat = @NguoiCham,
                    Notification = N'Đang chấm'
                WHERE ID = @ID";

                    cmd.Parameters.AddWithValue("@KyNang", diemKyNang);
                    cmd.Parameters.AddWithValue("@KinhNghiem", diemKinhNghiem);
                    cmd.Parameters.AddWithValue("@DuAn", diemDuAn);
                    cmd.Parameters.AddWithValue("@TongDiem", tongDiem);
                    cmd.Parameters.AddWithValue("@NhanXet", txtNhanXetKyThuat.Text);
                    cmd.Parameters.AddWithValue("@NguoiCham", userName);
                    cmd.Parameters.AddWithValue("@ID", cvId);
                }

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Người chấm: " + userName);
                    MessageBox.Show("Lưu điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không lưu được điểm. Vui lòng kiểm tra lại ID CV!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
