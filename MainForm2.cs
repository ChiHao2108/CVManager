using DocumentFormat.OpenXml.Spreadsheet;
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

namespace CVManager
{
    public partial class MainForm2 : Form
    {
        private string connectionString = "Server=DESKTOP-BKDURLB\\MSSQLSERVER01; Database=CVManager; Integrated Security=True;";
        private string username;
        private int userId;

        private string role;
        private string originalGreeting;

        public MainForm2()
        {
            InitializeComponent();
            LoadUserList();
        }

        public MainForm2(string username, string role)
        {
            InitializeComponent();
            this.username = username;
            lblGreeting.Text = "Hello, " + username;
            LoadUserList();
            this.WindowState = FormWindowState.Maximized;
            this.role = role;

            originalGreeting = lblGreeting.Text + "   "; // thêm khoảng trắng để tạo hiệu ứng mượt
            timerMarquee.Start(); // chạy Timer
        }

        private void LoadUserList()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ID, Username, Role, CreatedDate FROM Users";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUsers.DataSource = dt; // 👉 Hiển thị danh sách User lên DataGridView

                    // Đổi tên cột "ID" thành "ID User"
                    dgvUsers.Columns["ID"].HeaderText = "ID tài khoản";

                    dgvUsers.AllowUserToAddRows = false;

                    dgvUsers.ReadOnly = true;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID, Username 
                         FROM Users 
                         WHERE ID LIKE @Keyword OR Username LIKE @Keyword";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUsers.DataSource = dt;
                }
            }
        }

        private void btnRefreshList_Click(object sender, EventArgs e)
        {
            LoadUserList();
            txtSearch.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                int selectedUserId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);
                string selectedUsername = dgvUsers.SelectedRows[0].Cells["Username"].Value.ToString();
                string selectedUserRole = dgvUsers.SelectedRows[0].Cells["Role"].Value.ToString().Trim().ToLower(); // Trim và ToLower để chắc chắn

                string currentRole = Program.currentUserRole?.Trim().ToLower();
                string currentUsername = Program.currentUserName?.Trim().ToLower();

                // ⚠ Không cho xóa chính tài khoản đang đăng nhập
                if (selectedUserId == userId || selectedUsername.ToLower() == currentUsername)
                {
                    MessageBox.Show("Bạn không thể xóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ⚠ Chỉ admin mới được xóa tài khoản admin khác
                if (selectedUserRole == "admin" && currentRole != "admin")
                {
                    MessageBox.Show("Chỉ admin mới có quyền xóa tài khoản admin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Users WHERE ID = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedUserId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Đã xóa tài khoản thành công!");
                    LoadUserList();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa!", "Thông báo");
            }
        }
    




        private void btnCreateAD_Click(object sender, EventArgs e)
        {
            CreateAdminForm createAdminForm = new CreateAdminForm();

            // Hiển thị form tạo admin, chờ người dùng đóng
            if (createAdminForm.ShowDialog() == DialogResult.OK)
            {
                LoadUserList(); // 👉 Tải lại danh sách user sau khi thêm thành công
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm(userId, username, role); // ✅ Gọi đúng constructor
            mainForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            StatisticsForm statisForm = new StatisticsForm(username, userId, this);
            statisForm.Show();
            this.Hide();
        }

        private void timerMarquee_Tick(object sender, EventArgs e)
        {
            originalGreeting = originalGreeting.Substring(1) + originalGreeting[0];
            lblGreeting.Text = originalGreeting;
        }

        private void MainForm2_Load(object sender, EventArgs e)
        {
            // Kiểm tra nếu người dùng không phải admin
            if (Program.currentUserRole?.Trim().ToLower() != "admin")
            {
                btnDelete.Visible = false; // Ẩn nút xóa
            }
        }
    }
}
