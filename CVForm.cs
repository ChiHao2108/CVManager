using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CVManager
{
    public partial class CVForm : Form
    {
        public string connectionString = "Server=DESKTOP-BKDURLB\\MSSQLSERVER01; Database=CVManager; Integrated Security=True;";
        public int? selectedID = null; 
        public string avatarPath = "";
        private int userId;


        private void InitializeSkills()
        {
            // Danh sách kỹ năng lập trình & CSDL
            string[] programmingSkills = { "HTML/CSS", "JavaScript", "Java", "PHP", "Python", "C", "C++", "C#",
                                           "Kotlin", "Swift", "Ruby", "MySQL", "MongoDB", "Redis", "Oracle" };

            // Danh sách công cụ & framework
            string[] toolsFrameworks = { "React.js", "Angular", "Laravel", "ASP.NET", "Flutter", "Unity", "WinForms",
                                         "VS Code", "Eclipse", "PyCharm", "Android Studio" };

            // Tạo checkbox cho từng nhóm
            AddSkillsToGroupBox(programmingSkills, groupProgrammingSkills, 5);
            AddSkillsToGroupBox(toolsFrameworks, groupToolsFrameworks, 4);
        }

        public CVForm()
        {
            InitializeComponent();
            InitializeSkills();
            this.ActiveControl = txtFullName; // Giải pháp nhanh gọn!
        }

        public CVForm(int cvID)
        {
            InitializeComponent();
            selectedID = cvID;           // GÁN GIÁ TRỊ
            LoadCVData();                // Gọi hàm load dữ liệu
        }

        public CVForm(int userId, int? cvId = null)
        {
            InitializeComponent();
            this.userId = userId;
            this.WindowState = FormWindowState.Maximized;
            InitializeSkills();

            if (cvId.HasValue)
            {
                selectedID = cvId.Value;
                LoadCVData();  // chỉnh sửa
            }
            // else: tạo mới → không load
        }

        public CVForm(int selectedID, int userId, bool isEditing)
        {
            InitializeComponent();
            this.selectedID = selectedID;
            this.userId = userId;
            InitializeSkills();   // 👉 Load danh sách kỹ năng (nếu có)
            LoadCVData();        // 👉 Load dữ liệu CV từ selectedID để sửa
            this.WindowState = FormWindowState.Maximized;
        }

        private void CVForm_Load(object sender, EventArgs e)
        {
            // Danh sách kỹ năng lập trình & CSDL
            string[] programmingSkills = { "HTML/CSS", "JavaScript", "Java", "PHP", "Python", "C", "C++", "C#",
                                   "Kotlin", "Swift", "Ruby", "MySQL", "MongoDB", "Redis", "Oracle" };

            // Danh sách công cụ & framework
            string[] toolsFrameworks = { "React.js", "Angular", "Laravel", "ASP.NET", "Flutter", "Unity", "WinForms",
                                 "VS Code", "Eclipse", "PyCharm", "Android Studio" };

            // Tạo checkbox cho kỹ năng lập trình & CSDL (5 cột mỗi hàng)
            AddSkillsToGroupBox(programmingSkills, groupProgrammingSkills, 5);

            // Tạo checkbox cho công cụ & framework (4 cột mỗi hàng)
            AddSkillsToGroupBox(toolsFrameworks, groupToolsFrameworks, 4);

            this.AcceptButton = btnSave; // btnDangNhap là nút đăng nhập
        }

        private void LoadCVData()
        {
            if (selectedID == null) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM CVs WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", selectedID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtFullName.Text = reader["FullName"].ToString();
                            dtpBirthDate.Value = Convert.ToDateTime(reader["BirthDate"]);
                            txtEmail.Text = reader["Email"].ToString();
                            txtPhone.Text = reader["Phone"].ToString();
                            txtLinkedIn.Text = reader["LinkedIn"].ToString();
                            txtGitHub.Text = reader["GitHub"].ToString();
                            txtFacebook.Text = reader["Facebook"].ToString();
                            txtZalo.Text = reader["Zalo"].ToString();
                            txtCareerObjective.Text = reader["CareerObjective"].ToString();
                            txtEducation.Text = reader["Education"].ToString();
                            txtCertifications.Text = reader["Certifications"].ToString();
                            txtProjects.Text = reader["Projects"].ToString();
                            txtExperience.Text = reader["Experience"].ToString();
                            avatarPath = reader["Avatar"].ToString();

                            if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                                picAvatar.Image = Image.FromFile(avatarPath);
                            else
                                picAvatar.Image = null;

                            SetCheckedSkills(reader["Skills"].ToString());
                        }
                    }
                }
            }
        }

        private void AddSkillsToGroupBox(string[] skills, GroupBox groupBox, int columns)
        {
            int x = 10, y = 20, rowHeight = 30, colWidth = 100, count = 0;

            foreach (string skill in skills)
            {
                CheckBox chk = new CheckBox
                {
                    Text = skill,
                    Location = new Point(x, y),
                    AutoSize = true
                };
                groupBox.Controls.Add(chk);

                count++;
                if (count % columns == 0) { x = 10; y += rowHeight; }
                else { x += colWidth; }
            }

        }

        private void SetCheckedSkills(string skills)
        {
            string[] skillArray = skills.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

            foreach (CheckBox chk in groupProgrammingSkills.Controls.OfType<CheckBox>())
                chk.Checked = skillArray.Contains(chk.Text);

            foreach (CheckBox chk in groupToolsFrameworks.Controls.OfType<CheckBox>())
                chk.Checked = skillArray.Contains(chk.Text);
        }

        private void SetCheckedSkills(GroupBox groupBox, string skills)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = skills.Contains(checkBox.Text);
                }
            }
        }

        private string GetSelectedSkills()
        {
            return string.Join(", ",
                groupProgrammingSkills.Controls.OfType<CheckBox>().Where(chk => chk.Checked).Select(chk => chk.Text)
                .Concat(groupToolsFrameworks.Controls.OfType<CheckBox>().Where(chk => chk.Checked).Select(chk => chk.Text)));
        }

        private void SaveOrUpdateCV()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query;

                if (selectedID == null) // Nếu là thêm mới
                {
                    query = @"INSERT INTO CVs (FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Certifications, Experience, Projects, Skills, Avatar)
                      OUTPUT INSERTED.ID
                      VALUES (@FullName, @BirthDate, @Email, @Phone, @LinkedIn, @GitHub, @Facebook, @Zalo, @CareerObjective, @Education, @Certifications, @Experience, @Projects, @Skills, @Avatar)";
                }
                else // Nếu là cập nhật
                {
                    query = @"UPDATE CVs SET FullName=@FullName, BirthDate=@BirthDate, Email=@Email, Phone=@Phone, 
                      LinkedIn=@LinkedIn, GitHub=@GitHub, Facebook=@Facebook, Zalo=@Zalo, CareerObjective=@CareerObjective, 
                      Education=@Education, Certifications=@Certifications, Experience=@Experience, 
                      Projects=@Projects, Skills=@Skills, Avatar=@Avatar 
                      WHERE ID=@ID";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@BirthDate", dtpBirthDate.Value);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@LinkedIn", txtLinkedIn.Text);
                    cmd.Parameters.AddWithValue("@GitHub", txtGitHub.Text);
                    cmd.Parameters.AddWithValue("@Facebook", txtFacebook.Text);
                    cmd.Parameters.AddWithValue("@Zalo", txtZalo.Text);
                    cmd.Parameters.AddWithValue("@CareerObjective", txtCareerObjective.Text);
                    cmd.Parameters.AddWithValue("@Education", txtEducation.Text);
                    cmd.Parameters.AddWithValue("@Certifications", txtCertifications.Text);
                    cmd.Parameters.AddWithValue("@Experience", txtExperience.Text);
                    cmd.Parameters.AddWithValue("@Projects", txtProjects.Text);
                    cmd.Parameters.AddWithValue("@Skills", GetSelectedSkills());
                    cmd.Parameters.AddWithValue("@Avatar", avatarPath);

                    if (selectedID == null) // Nếu là thêm mới, lấy ID vừa tạo
                    {
                        selectedID = (int)cmd.ExecuteScalar();
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void UpdateDatabaseAvatar(string newAvatarPath)
        {
            string query = "UPDATE CVs SET Avatar = @Avatar WHERE ID = @CV_ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Avatar", avatarPath);  // Truyền đường dẫn ảnh
                cmd.Parameters.AddWithValue("@CV_ID", selectedID);   // ID của CV cần cập nhật

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /////////////////////////////////////////////////////////////////////////

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Đặt DialogResult để form chính biết không thay đổi gì
            this.Close();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                avatarPath = ofd.FileName;
                picAvatar.Image = Image.FromFile(avatarPath);
            }
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            // Lưu hoặc cập nhật dữ liệu trước khi mở trang xem trước
            SaveOrUpdateCV();

            if (selectedID != null) // Nếu có ID tức là CV đã được lưu
            {
                PreviewForm preview = new PreviewForm(selectedID.Value);
                preview.ShowDialog();
            }
            else
            {
                MessageBox.Show("Bạn cần lưu CV trước khi xem mẫu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoveAvatar_Click(object sender, EventArgs e)
        {
            // Xóa ảnh đại diện
            picAvatar.Image = null;

            // Nếu bạn đang lưu đường dẫn ảnh, đặt về rỗng
            avatarPath = string.Empty;

            // Nếu bạn cần cập nhật CSDL khi gỡ ảnh
            UpdateDatabaseAvatar(null);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query;

                if (selectedID == null)
                {
                    query = @"INSERT INTO CVs (FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, 
                              CareerObjective, Education, Certifications, Experience, Projects, Skills, Avatar, UserID, CreatedDate) 
                              VALUES (@FullName, @BirthDate, @Email, @Phone, @LinkedIn, @GitHub, @Facebook, @Zalo, 
                              @CareerObjective, @Education, @Certifications, @Experience, @Projects, @Skills, @Avatar, @UserID,  @CreatedDate)";
                }
                else
                {
                    query = @"UPDATE CVs SET FullName=@FullName, BirthDate=@BirthDate, Email=@Email, Phone=@Phone, 
                              LinkedIn=@LinkedIn, GitHub=@GitHub, Facebook=@Facebook, Zalo=@Zalo, CareerObjective=@CareerObjective, 
                              Education=@Education, Certifications=@Certifications, Experience=@Experience, 
                              Projects=@Projects, Skills=@Skills, Avatar=@Avatar WHERE ID=@ID";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@BirthDate", dtpBirthDate.Value);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@LinkedIn", txtLinkedIn.Text);
                    cmd.Parameters.AddWithValue("@GitHub", txtGitHub.Text);
                    cmd.Parameters.AddWithValue("@Facebook", txtFacebook.Text);
                    cmd.Parameters.AddWithValue("@Zalo", txtZalo.Text);
                    cmd.Parameters.AddWithValue("@CareerObjective", txtCareerObjective.Text);
                    cmd.Parameters.AddWithValue("@Education", txtEducation.Text);
                    cmd.Parameters.AddWithValue("@Certifications", txtCertifications.Text);
                    cmd.Parameters.AddWithValue("@Experience", txtExperience.Text);
                    cmd.Parameters.AddWithValue("@Projects", txtProjects.Text);
                    cmd.Parameters.AddWithValue("@Skills", GetSelectedSkills());
                    cmd.Parameters.AddWithValue("@Avatar", avatarPath);
                    cmd.Parameters.AddWithValue("@UserID", userId); // 👉 userId đã truyền vào
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    if (selectedID != null)
                        cmd.Parameters.AddWithValue("@ID", selectedID);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Lưu CV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        //////////////////////////////////////////////////////////////////////
        private void LoadCVData(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM CVs WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtFullName.Text = reader.IsDBNull(reader.GetOrdinal("FullName")) ? "" : reader["FullName"].ToString();
                            dtpBirthDate.Value = reader.IsDBNull(reader.GetOrdinal("BirthDate")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("BirthDate"));
                            txtEmail.Text = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader["Email"].ToString();
                            txtPhone.Text = reader.IsDBNull(reader.GetOrdinal("Phone")) ? "" : reader["Phone"].ToString();
                            txtLinkedIn.Text = reader.IsDBNull(reader.GetOrdinal("LinkedIn")) ? "" : reader["LinkedIn"].ToString();
                            txtGitHub.Text = reader.IsDBNull(reader.GetOrdinal("GitHub")) ? "" : reader["GitHub"].ToString();
                            txtFacebook.Text = reader.IsDBNull(reader.GetOrdinal("Facebook")) ? "" : reader["Facebook"].ToString();
                            txtZalo.Text = reader.IsDBNull(reader.GetOrdinal("Zalo")) ? "" : reader["Zalo"].ToString();
                            txtCareerObjective.Text = reader.IsDBNull(reader.GetOrdinal("CareerObjective")) ? "" : reader["CareerObjective"].ToString();
                            txtEducation.Text = reader.IsDBNull(reader.GetOrdinal("Education")) ? "" : reader["Education"].ToString();
                            txtCertifications.Text = reader.IsDBNull(reader.GetOrdinal("Certifications")) ? "" : reader["Certifications"].ToString();
                            txtProjects.Text = reader.IsDBNull(reader.GetOrdinal("Projects")) ? "" : reader["Projects"].ToString();
                            txtExperience.Text = reader.IsDBNull(reader.GetOrdinal("Experience")) ? "" : reader["Experience"].ToString();

                            avatarPath = reader.IsDBNull(reader.GetOrdinal("Avatar")) ? "" : reader["Avatar"].ToString();
                            if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                            {
                                picAvatar.Image = Image.FromFile(avatarPath);
                            }
                            else
                            {
                                picAvatar.Image = null;
                            }

                            string skills = reader.IsDBNull(reader.GetOrdinal("Skills")) ? "" : reader["Skills"].ToString();
                            SetCheckedSkills(groupProgrammingSkills, skills);
                            SetCheckedSkills(groupToolsFrameworks, skills);
                        }
                    }
                }
            }
        }

        private void SetSelectedSkills(string skills)
        {
            string[] skillArray = skills.Split(',');

            foreach (CheckBox chk in groupProgrammingSkills.Controls.OfType<CheckBox>())
            {
                chk.Checked = skillArray.Contains(chk.Text.Trim());
            }

            foreach (CheckBox chk in groupToolsFrameworks.Controls.OfType<CheckBox>())
            {
                chk.Checked = skillArray.Contains(chk.Text.Trim());
            }
        }

    }
}
