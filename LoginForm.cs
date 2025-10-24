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

    public partial class LoginForm : Form
    {

        private string connectionString = "Data Source=DESKTOP-BKDURLB\\MSSQLSERVER01;Initial Catalog=CVManager;Integrated Security=True";

        public LoginForm()
        {
            InitializeComponent();
            this.ActiveControl = txtUsername; // Giải pháp nhanh gọn!
            this.WindowState = FormWindowState.Maximized;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnLogin; // btnDangNhap là nút đăng nhập

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string role = reader["Role"].ToString();
                        int userId = Convert.ToInt32(reader["ID"]);
                        string fetchedUsername = reader["Username"].ToString();

                        // 👉 GÁN CẢ 2 GIÁ TRỊ TOÀN CỤC
                        Program.currentUserRole = role;
                        Program.currentUserName = fetchedUsername;

                        if (role == "admin" || role == "hr-chuyenmon" || role == "hr-kythuat")
                        {
                            MainForm mainForm = new MainForm(userId, fetchedUsername, role);
                            mainForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("UserID hiện tại: " + userId);
                            UserForm userForm = new UserForm(userId, fetchedUsername);
                            userForm.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show();
                    }
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm  registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide(); // Ẩn LoginForm (nếu muốn)
        }
    }
}
