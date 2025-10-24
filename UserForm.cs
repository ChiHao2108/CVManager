using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CVManager
{
    public partial class UserForm : Form
    {
        private string username; 
        private int userId;      
        public string connectionString = "Server=DESKTOP-BKDURLB\\MSSQLSERVER01; Database=CVManager; Integrated Security=True;";

        private string originalGreeting;

        public UserForm()
        {
            InitializeComponent();

        }

        public UserForm(int userId, string username)
        {
            InitializeComponent();
            this.userId = userId;
            this.username = username;
            lblGreeting.Text = "Hello, " + username;
            LoadUserCVs();  // 👉 Load luôn ở đây
            this.WindowState = FormWindowState.Maximized;

            originalGreeting = lblGreeting.Text + "   "; // thêm khoảng trắng để tạo hiệu ứng mượt
            timerMarquee.Start(); // chạy Timer
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            LoadUserCVs(); // 👉 Load danh sách CV
            UpdateRowColors();
        }

        private void LoadUserCVs()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT ID, FullName, CreatedDate, Skills, Status, Notification, BirthDate, Email, Phone, Education, Certifications, CareerObjective, Experience, Projects, NguoiChamChuyenMon, NguoiChamKyThuat
                         FROM CVs 
                         WHERE UserID = @UserID
                         ORDER BY ID DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUserCVs.DataSource = dt;
                }

                // ✅ Bật chế độ xuống hàng
                dgvUserCVs.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvUserCVs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                // ✅ Tắt tự động điều chỉnh cột
                dgvUserCVs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                // ✅ Định dạng ngày: dd/MM/yy
                if (dgvUserCVs.Columns.Contains("CreatedDate"))
                {
                    dgvUserCVs.Columns["CreatedDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvUserCVs.Columns.Contains("BirthDate"))
                {
                    dgvUserCVs.Columns["BirthDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                dgvUserCVs.Columns["ID"].HeaderText = "Mã CV";
                dgvUserCVs.Columns["ID"].Width = 80;

                dgvUserCVs.Columns["FullName"].HeaderText = "Họ Tên";
                dgvUserCVs.Columns["FullName"].Width = 120;

                dgvUserCVs.Columns["BirthDate"].HeaderText = "Ngày Sinh";
                dgvUserCVs.Columns["BirthDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvUserCVs.Columns["BirthDate"].Width = 100;

                dgvUserCVs.Columns["Email"].HeaderText = "Email";
                dgvUserCVs.Columns["Email"].Width = 150;

                dgvUserCVs.Columns["Phone"].HeaderText = "SĐT";
                dgvUserCVs.Columns["Phone"].Width = 100;

                dgvUserCVs.Columns["Education"].HeaderText = "Học Vấn";
                dgvUserCVs.Columns["Education"].Width = 150;

                dgvUserCVs.Columns["Skills"].HeaderText = "Kỹ Năng";
                dgvUserCVs.Columns["Skills"].Width = 150;

                dgvUserCVs.Columns["Certifications"].HeaderText = "Chứng Chỉ";
                dgvUserCVs.Columns["Certifications"].Width = 150;

                dgvUserCVs.Columns["CareerObjective"].HeaderText = "Mục Tiêu";
                dgvUserCVs.Columns["CareerObjective"].Width = 200;

                dgvUserCVs.Columns["Experience"].HeaderText = "Kinh Nghiệm";
                dgvUserCVs.Columns["Experience"].Width = 200;

                dgvUserCVs.Columns["Projects"].HeaderText = "Dự Án";
                dgvUserCVs.Columns["Projects"].Width = 200;

                dgvUserCVs.Columns["CreatedDate"].HeaderText = "Ngày Tạo";
                dgvUserCVs.Columns["CreatedDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvUserCVs.Columns["CreatedDate"].Width = 100;

                dgvUserCVs.Columns["Status"].HeaderText = "Trạng Thái";
                dgvUserCVs.Columns["Status"].Width = 100;

                dgvUserCVs.Columns["Notification"].HeaderText = "Thông Báo";
                dgvUserCVs.Columns["Notification"].Width = 120;

                // Ẩn cột "Status", "NguoiChamChuyenMon", "NguoiChamKyThuat"
                dgvUserCVs.Columns["Status"].Visible = false;
                dgvUserCVs.Columns["NguoiChamChuyenMon"].Visible = false;
                dgvUserCVs.Columns["NguoiChamKyThuat"].Visible = false;

                // ✅ Tô màu dòng có thông báo
                foreach (DataGridViewRow row in dgvUserCVs.Rows)
                {
                    if (row.IsNewRow) continue; // Bỏ qua dòng trống

                    var statusCell = row.Cells["Status"].Value;

                    if (statusCell != null && statusCell != DBNull.Value)
                    {
                        string statusText = statusCell.ToString().ToLower(); // Chuyển thành chữ thường để so sánh dễ dàng

                        if (!string.IsNullOrWhiteSpace(statusText))
                        {
                            // Kiểm tra trạng thái và tô màu phù hợp
                            if (statusText == "approved")
                            {
                                row.DefaultCellStyle.BackColor = Color.LightGreen; // Màu xanh nhạt cho "Approved"
                            }
                            else if (statusText == "rejected")
                            {
                                row.DefaultCellStyle.BackColor = Color.LightCoral; // Màu đỏ nhạt cho "Rejected"
                            }
                            else
                            {
                                row.DefaultCellStyle.BackColor = Color.White; // Màu mặc định nếu trạng thái không phải "Approved" hoặc "Rejected"
                            }
                        }
                    }
                }

                dgvUserCVs.AllowUserToAddRows = false; // Xoá dòng trống cuối
                dgvUserCVs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells; // Tự giãn cột
                dgvUserCVs.DefaultCellStyle.WrapMode = DataGridViewTriState.True; // Xuống dòng
                dgvUserCVs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // Tự giãn dòng

                dgvUserCVs.ReadOnly = true;
            }
        }

        private void UpdateRowColors()
        {
            if (!dgvUserCVs.Columns.Contains("Status"))
                return; // Nếu không có cột "Status", thoát luôn

            foreach (DataGridViewRow row in dgvUserCVs.Rows)
            {
                if (row.Cells["Status"].Value != null)
                {
                    string status = row.Cells["Status"].Value.ToString();
                    if (status == "Approved")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (status == "Rejected")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                    else if (status == "Đang chấm")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                    else if (status == "Chờ duyệt")
                    {
                        row.DefaultCellStyle.BackColor = Color.Aqua;
                        // ✅ Cập nhật lại thông báo ở cột Notification
                        row.Cells["Notification"].Value = "Chờ duyệt"; // Đặt thông báo là "Chờ duyệt"
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }




        /// ////////////////////////////////////////////////////////

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim(); // TextBox nhập từ khóa

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID, FullName, Email, Skills, CreatedDate, Status FROM CVs 
                         WHERE UserID = @UserID 
                         AND (FullName LIKE @Keyword OR Email LIKE @Keyword)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUserCVs.DataSource = dt;
                }
            }

            UpdateRowColors(); // 🔥 Cập nhật lại màu sau khi tìm kiếm
        }

        private void btnRefreshList_Click(object sender, EventArgs e)
        {
            LoadUserCVs(); // 👉 Gọi lại hàm load dữ liệu đầy đủ
            txtSearch.Clear();
            UpdateRowColors(); // 🔥 Cập nhật lại màu sau khi làm mới danh sách
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if (dgvUserCVs.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dgvUserCVs.SelectedRows[0].Cells["ID"].Value);
                PreviewForm preview = new PreviewForm(selectedId);
                preview.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một CV để xem trước!", "Thông báo");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUserCVs.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dgvUserCVs.SelectedRows[0].Cells["ID"].Value);

                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa CV này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM CVs WHERE ID = @ID AND UserID = @UserID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedId);
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadUserCVs(); // 👉 Làm mới danh sách
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một CV để xóa!", "Thông báo");
            }
        }

        private void btnCreateCV_Click(object sender, EventArgs e)
        {
            // Trong UserForm
            CVForm createCV = new CVForm(userId, null);  // Tạo mới → null
            if (createCV.ShowDialog() == DialogResult.OK)
            {
                LoadUserCVs();
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUserCVs.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dgvUserCVs.SelectedRows[0].Cells["ID"].Value);

                // Mở form CVForm để chỉnh sửa, truyền selectedID và userId
                CVForm editCV = new CVForm(selectedId, userId, isEditing: true);

                if (editCV.ShowDialog() == DialogResult.OK)
                {
                    LoadUserCVs(); // Cập nhật lại danh sách sau khi sửa
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một CV để sửa!", "Thông báo");
            }
        }

        private void timerMarquee_Tick(object sender, EventArgs e)
        {
            originalGreeting = originalGreeting.Substring(1) + originalGreeting[0];
            lblGreeting.Text = originalGreeting;
        }
    }
}
