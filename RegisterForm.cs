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
    public partial class RegisterForm : Form
    {

        private string connectionString = "Data Source=DESKTOP-BKDURLB\\MSSQLSERVER01;Initial Catalog=CVManager;Integrated Security=True";

        public RegisterForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnRegister; // btnDangNhap là nút đăng nhập
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtNewUsername.Text.Trim();
            string password = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu không khớp!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show("Tên người dùng đã tồn tại!");
                        return;
                    }
                }

                string insertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, 'user')";
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đăng ký thành công!");
                    this.Close(); // Đóng RegisterForm
                }
            }

            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide(); // Ẩn LoginForm (nếu muốn)
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide(); // Ẩn LoginForm (nếu muốn)
        }
    }
}
