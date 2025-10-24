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
    public partial class CreateAdminForm : Form
    {
        private string connectionString = "Server=DESKTOP-BKDURLB\\MSSQLSERVER01; Database=CVManager; Integrated Security=True;";

        public CreateAdminForm()
        {
            InitializeComponent();
        }

        private void CreateAdminForm_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnLogin;

            // Thiết lập danh sách vai trò
            Dictionary<string, string> roles = new Dictionary<string, string>
            {
                { "Quản trị viên", "admin" },
                { "HR Chuyên môn", "hr-chuyenmon" },
                { "HR Kỹ thuật", "hr-kythuat" }
            };

            cboRole.DataSource = new BindingSource(roles, null);
            cboRole.DisplayMember = "Key";   // Hiển thị đẹp
            cboRole.ValueMember = "Value";   // Lưu giá trị thực
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string selectedRole = ((KeyValuePair<string, string>)cboRole.SelectedItem).Value;

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Username và Password.", "Thông báo");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra trùng username
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Username đã tồn tại. Vui lòng chọn tên khác.", "Thông báo");
                        return;
                    }
                }

                // Thêm tài khoản với vai trò đã chọn
                string insertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Role", selectedRole);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Tạo tài khoản thành công!", "Thông báo");
            this.DialogResult = DialogResult.OK; // Trả kết quả cho MainForm
            this.Close(); // Đóng form
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form
        }

        
    }
}
