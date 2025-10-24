
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CVManager
{

    public partial class MainForm : Form
    {

        public string connectionString = "Server=DESKTOP-BKDURLB\\MSSQLSERVER01; Database=CVManager; Integrated Security=True;";
        private string username; 
        private int userId;  
        private DataTable originalData;

        private string role; // Thêm dòng này
        private string originalGreeting;
        public static string currentUserRole = ""; // gán khi đăng nhập


        public MainForm()
        {
            InitializeComponent();
            LoadCVList();

        }

        public MainForm(int userId, string username, string role)
        {
            InitializeComponent();
            this.userId = userId;  // Gán biến userId
            this.username = username;
            lblGreeting.Text = "Hello, " + username;
            LoadCVList();
            this.WindowState = FormWindowState.Maximized;

            this.role = role;

            ApplyRolePermissions(); // kiểm tra và ẩn nút nếu cần
            originalGreeting = lblGreeting.Text + "   "; // thêm khoảng trắng để tạo hiệu ứng mượt
            timerMarquee.Start(); // chạy Timer
        }

        private void ApplyRolePermissions()
        {
            if (role == "admin")
            {
                // Admin được phép phê duyệt CV
                btnApproveCV.Visible = true;
                btnApproveCV.Text = "Chấm CV đạt";
                btnPendingCV.Visible = false;
                btnPendingCV.Text = "Chưa chấm";

                // Các nút quản lý khác hiển thị đầy đủ
                btnXemDiemCV.Visible = true;
                btnRejectCV.Visible = true;
                btnCreateCV.Visible = true;
                btnEdit.Visible = true;
                btnDelete.Visible = true;
            }
            else if (role == "hr-chuyenmon" || role == "hr-kythuat")
            {
                // HR không được duyệt CV
                btnApproveCV.Visible = true;
                btnApproveCV.Text = "Chấm điểm CV";
                btnPendingCV.Visible = true;
                btnPendingCV.Text = "Xóa điểm số, nhận xét";

                // Ẩn các chức năng không liên quan
                btnXemDiemCV.Visible = false;
                btnRejectCV.Visible = false;
                btnCreateCV.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            // Danh sách kỹ năng lập trình
            string[] programmingSkills = {
        "HTML/CSS", "JavaScript", "Java", "PHP", "Python", "C", "C++", "C#",
        "Kotlin", "Swift", "Ruby", "MySQL", "MongoDB", "Redis", "Oracle"  };

            // Danh sách công cụ & framework
            string[] toolsFrameworks = {
        "React.js", "Angular", "Laravel", "ASP.NET", "Flutter", "Unity", "WinForms",
        "VS Code", "Eclipse", "PyCharm", "Android Studio" };

            // Gộp danh sách kỹ năng và công cụ
            List<string> allSkills = new List<string>();
            allSkills.AddRange(programmingSkills);
            allSkills.AddRange(toolsFrameworks);

            // Thêm vào CheckedListBox
            clbSkills.Items.AddRange(allSkills.ToArray());

            this.AcceptButton = btnPrintPreview; // btnDangNhap là nút đăng nhập

            cboFilterStatus.Items.Add("Tất cả");
            cboFilterStatus.Items.Add("Đạt yêu cầu");
            cboFilterStatus.Items.Add("Chờ duyệt");
            cboFilterStatus.Items.Add("Chưa đạt");
            cboFilterStatus.Items.Add("Đang chấm");
            cboFilterStatus.Items.Add("Chưa chấm");
            cboFilterStatus.SelectedIndex = 0; // Mặc định chọn "Tất cả"

            LoadCVList();
            dgvCVList.Sorted += (s, args) => ApplyRowColors();
        }

        public void LoadCVList()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Notification, ID, UserID, FullName, Email,BirthDate, DiemChuyenMon, NhanXetChuyenMon, NguoiChamChuyenMon, DiemKyThuat, NhanXetKyThuat, NguoiChamKyThuat, TongDiem, CreatedDate, Status  FROM CVs  ORDER BY ID DESC"; // Chọn các cột cần hiển thị

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCVList.DataSource = dt; // Cập nhật danh sách trên DataGridView

                    // ✅ Bật chế độ xuống hàng
                    dgvCVList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvCVList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    // ✅ Tắt tự động điều chỉnh cột
                    dgvCVList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    dgvCVList.Columns["Notification"].HeaderText = "Trạng thái";
                    dgvCVList.Columns["Notification"].Width = 120;

                    dgvCVList.Columns["ID"].HeaderText = "Mã CV";
                    dgvCVList.Columns["ID"].Width = 80;

                    dgvCVList.Columns["UserID"].HeaderText = "ID tài khoản";
                    dgvCVList.Columns["UserID"].Width = 100;

                    dgvCVList.Columns["FullName"].HeaderText = "Họ và tên";
                    dgvCVList.Columns["FullName"].Width = 120;

                    dgvCVList.Columns["Email"].HeaderText = "Email";
                    dgvCVList.Columns["Email"].Width = 150;

                    if (dgvCVList.Columns.Contains("BirthDate"))
                    {
                        dgvCVList.Columns["BirthDate"].HeaderText = "Ngày sinh";
                        dgvCVList.Columns["BirthDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgvCVList.Columns["BirthDate"].Width = 100;
                    }

                    dgvCVList.Columns["DiemChuyenMon"].HeaderText = "Điểm chuyên môn";
                    dgvCVList.Columns["DiemChuyenMon"].Width = 120;

                    dgvCVList.Columns["NhanXetChuyenMon"].HeaderText = "Nhận xét chuyên môn";
                    dgvCVList.Columns["NhanXetChuyenMon"].Width = 200;
                    dgvCVList.Columns["NhanXetChuyenMon"].DefaultCellStyle.WrapMode = DataGridViewTriState.False;

                    dgvCVList.Columns["NguoiChamChuyenMon"].HeaderText = "Người chấm chuyên môn";
                    dgvCVList.Columns["NguoiChamChuyenMon"].Width = 150;

                    dgvCVList.Columns["DiemKyThuat"].HeaderText = "Điểm kỹ thuật";
                    dgvCVList.Columns["DiemKyThuat"].Width = 120;

                    dgvCVList.Columns["NhanXetKyThuat"].HeaderText = "Nhận xét kỹ thuật";
                    dgvCVList.Columns["NhanXetKyThuat"].Width = 200;
                    dgvCVList.Columns["NhanXetKyThuat"].DefaultCellStyle.WrapMode = DataGridViewTriState.False;

                    dgvCVList.Columns["NguoiChamKyThuat"].HeaderText = "Người chấm kỹ thuật";
                    dgvCVList.Columns["NguoiChamKyThuat"].Width = 150;

                    dgvCVList.Columns["TongDiem"].HeaderText = "Tổng điểm";
                    dgvCVList.Columns["TongDiem"].Width = 100;

                    dgvCVList.Columns["Status"].Visible = false;


                    if (dgvCVList.Columns.Contains("CreatedDate"))
                    {
                        dgvCVList.Columns["CreatedDate"].HeaderText = "Ngày tạo";
                        dgvCVList.Columns["CreatedDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgvCVList.Columns["CreatedDate"].Width = 100;
                    }

                    if (dgvCVList.Columns.Contains("Notification"))
                    {
                        dgvCVList.Columns["Notification"].HeaderText = "Trạng thái";
                        dgvCVList.Columns["Notification"].Width = 120;


                        foreach (DataGridViewRow row in dgvCVList.Rows)
                        {
                            string nguoiChamChuyenMon = row.Cells["NguoiChamChuyenMon"].Value?.ToString();
                            string nguoiChamKyThuat = row.Cells["NguoiChamKyThuat"].Value?.ToString();
                            var notifyCell = row.Cells["Notification"].Value;
                            string status = notifyCell?.ToString()?.Trim().ToLower() ?? "";

                            // 1. Nếu trạng thái là "Mời phỏng vấn" hoặc "Chưa đạt", ưu tiên xử lý trước
                            if (status.Contains("mời phỏng vấn"))
                            {
                                row.Cells["Notification"].Value = "Mời phỏng vấn";
                                row.DefaultCellStyle.BackColor = Color.LightGreen; // Xanh lá
                                row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                            else if (status.Contains("chưa đạt"))
                            {
                                row.Cells["Notification"].Value = "Chưa đạt";
                                row.DefaultCellStyle.BackColor = Color.LightCoral; // Đỏ nhạt
                                row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                            // 2. Cả 2 người đã chấm → Chờ duyệt
                            else if (!string.IsNullOrEmpty(nguoiChamChuyenMon) && !string.IsNullOrEmpty(nguoiChamKyThuat))
                            {
                                row.Cells["Notification"].Value = "Chờ duyệt";
                                row.DefaultCellStyle.BackColor = Color.Aqua; // Xanh nhạt
                                row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                                // ✅ Cập nhật CSDL nếu status chưa là "Chờ duyệt"
                                string currentStatus = row.Cells["Status"].Value?.ToString();
                                int cvId = Convert.ToInt32(row.Cells["ID"].Value);

                                if (currentStatus != "Chờ duyệt")
                                {
                                    UpdateStatusInDatabase(cvId, "Chờ duyệt");
                                    row.Cells["Status"].Value = "Chờ duyệt"; // cập nhật lại cell luôn
                                }
                            }
                            // 3. Mới 1 người chấm → Đang chấm
                            else if (!string.IsNullOrEmpty(nguoiChamChuyenMon) || !string.IsNullOrEmpty(nguoiChamKyThuat))
                            {
                                row.Cells["Notification"].Value = "Đang chấm";
                                row.DefaultCellStyle.BackColor = Color.LightYellow; // Vàng nhạt
                                row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                            // 4. Nếu chưa có ai chấm gì hết
                            else
                            {
                                row.Cells["Notification"].Value = "Chưa chấm";
                                row.DefaultCellStyle.BackColor = Color.White; // Trắng
                                row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Italic);
                            }
                        }


                    }
                    dgvCVList.AllowUserToAddRows = false;
                    // ✅ Hiển thị thanh cuộn ngang
                    dgvCVList.ScrollBars = ScrollBars.Both;

                    dgvCVList.ReadOnly = true;

                }
            }
        }

        private void UpdateStatusInDatabase(int cvId, string newStatus)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string updateQuery = "UPDATE CVs SET Status = @Status WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@ID", cvId);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void LoadCVList(string search = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ID, FullName, BirthDate, Email, Phone, Education, Certifications, Skills, 
                        Experience, CareerObjective, Projects, Selected, Status  -- Thêm cột Status
                 FROM CVs 
                 WHERE FullName LIKE @Search 
                    OR Email LIKE @Search 
                    OR CAST(UserID AS NVARCHAR) LIKE @Search";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCVList.DataSource = dt;

                    // Thêm cột checkbox nếu chưa có
                    if (!dgvCVList.Columns.Contains("SelectedCheckbox"))
                    {
                        DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                        checkBoxColumn.Name = "SelectedCheckbox";
                        checkBoxColumn.HeaderText = "Chọn";
                        checkBoxColumn.DataPropertyName = "Selected"; // Gán dữ liệu từ DB
                        dgvCVList.Columns.Insert(0, checkBoxColumn);
                    }

                    // Đặt lại trạng thái checkbox
                    foreach (DataGridViewRow row in dgvCVList.Rows)
                    {
                        if (row.Cells["Selected"].Value != DBNull.Value && row.Cells["Selected"].Value != null)
                        {
                            row.Cells["SelectedCheckbox"].Value = Convert.ToBoolean(row.Cells["Selected"].Value);
                        }
                        else
                        {
                            row.Cells["SelectedCheckbox"].Value = false; // Gán giá trị mặc định nếu NULL
                        }
                    }
                }
            }

            // Gọi lại hàm cập nhật màu sau khi load dữ liệu
            UpdateRowColors();
        }

        private void dgvCVList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu hàng hợp lệ
            if (e.RowIndex >= 0)
            {
                // Kiểm tra nếu cột SelectedCheckbox tồn tại
                if (dgvCVList.Columns.Contains("SelectedCheckbox") && e.ColumnIndex == dgvCVList.Columns["SelectedCheckbox"].Index)
                {
                    object cellValue = dgvCVList.Rows[e.RowIndex].Cells["ID"].Value;

                    if (cellValue == null || cellValue == DBNull.Value)
                    {
                        MessageBox.Show("Không thể xác định ID của CV!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    bool isChecked = Convert.ToBoolean(dgvCVList.Rows[e.RowIndex].Cells["SelectedCheckbox"].EditedFormattedValue);
                    int cvID = Convert.ToInt32(cellValue);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "UPDATE CVs SET Selected = @Selected WHERE ID = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Selected", isChecked);
                            cmd.Parameters.AddWithValue("@ID", cvID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }


        private void UpdateCVStatus(int cvID, string status, string feedback)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string updateQuery = "UPDATE CVs SET Status = @Status, Notification = @Feedback WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Feedback", feedback);
                    cmd.Parameters.AddWithValue("@ID", cvID);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadCVList(); // Cập nhật lại danh sách trên giao diện
            MessageBox.Show("Trạng thái CV đã đưa về 'Chưa chấm'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateRowColors()
        {
            foreach (DataGridViewRow row in dgvCVList.Rows)
            {
                if (row.Cells["Status"].Value != null)
                {
                    string status = row.Cells["Status"].Value.ToString();

                    if (status == "Approved") // CV đạt ✅
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (status == "Rejected") // CV rớt ❌
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                    else // CV chưa chấm ❓
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }

        private void ApplyRowColors()
        {
            foreach (DataGridViewRow row in dgvCVList.Rows)
            {
                var notifyCell = row.Cells["Notification"].Value;
                if (notifyCell != null && notifyCell != DBNull.Value)
                {
                    string status = notifyCell.ToString().Trim().ToLower();
                    if (status.Contains("mời phỏng vấn")) 
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                    else if (status.Contains("chờ duyệt")) 
                    {
                        row.DefaultCellStyle.BackColor = Color.Aqua;  
                        row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }

                    else if (status.Contains("chưa đạt")) 
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;  
                        row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }

                    else if (status.Contains("đang chấm"))
                    {
                        row.DefaultCellStyle.BackColor = Color.Aqua; 
                        row.Cells["Notification"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                    else
                    {
                        // Các trạng thái khác (tùy chọn)
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.Cells["Notification"].Value = "Chưa chấm";
                }
            }
        }

        //////////////////////////////////////////////////////////////////////

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCVList(txtSearch.Text.Trim());
        }

        private void btnCreateCV_Click(object sender, EventArgs e)
        {
            CVForm cvForm = new CVForm();
            cvForm.ShowDialog(); // Hiển thị CVForm dưới dạng dialog
            LoadCVList(); // Tải lại danh sách CV sau khi đóng CVForm
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCVList.SelectedRows.Count > 0)
            {
                int selectedID = Convert.ToInt32(dgvCVList.SelectedRows[0].Cells["ID"].Value);
                string status = dgvCVList.SelectedRows[0].Cells["Status"].Value.ToString();  // Lấy trạng thái của CV

                // Kiểm tra trạng thái của CV trước khi cho phép chỉnh sửa
                if (status == "Approved" || status == "Đang chấm" || status == "Chờ duyệt")
                {
                    MessageBox.Show("Không thể chỉnh sửa CV có trạng thái 'Approved', 'Đang chấm' hoặc 'Chờ duyệt'.", "Không thể chỉnh sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;  // Dừng lại, không thực hiện chỉnh sửa
                }

                CVForm cvForm = new CVForm(selectedID, userId, isEditing: true);  // Đã có userId
                if (cvForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCVList();  // Cập nhật lại danh sách CV sau khi chỉnh sửa
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn CV để chỉnh sửa.");
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCVList.SelectedRows.Count > 0)
            {
                int selectedID = Convert.ToInt32(dgvCVList.SelectedRows[0].Cells["ID"].Value);
                string status = dgvCVList.SelectedRows[0].Cells["Status"].Value.ToString();  // Lấy trạng thái của CV

                // Kiểm tra trạng thái của CV trước khi cho phép xóa
                if (status == "Approved" || status == "Đang chấm" || status == "Chờ duyệt")
                {
                    MessageBox.Show("Không thể xóa CV có trạng thái 'Approved', 'Đang chấm' hoặc 'Chờ duyệt'.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;  // Dừng lại, không thực hiện xóa
                }

                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa CV này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM CVs WHERE ID = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", selectedID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadCVList();  // Cập nhật lại danh sách CV
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn CV để xóa.");
            }
        }


        private void btnAddCV_Click(object sender, EventArgs e)
        {
            CVForm cvForm = new CVForm();
            cvForm.FormClosed += (s, args) => LoadCVList(); // Tải lại danh sách sau khi đóng form
            cvForm.ShowDialog();
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if (dgvCVList.SelectedRows.Count > 0)
            {
                int selectedCVId = Convert.ToInt32(dgvCVList.SelectedRows[0].Cells["ID"].Value);

                PreviewForm preview = new PreviewForm(selectedCVId);
                preview.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một CV để xem mẫu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefreshList_Click(object sender, EventArgs e)
        {
            LoadCVList(); // Gọi lại hàm load danh sách CV
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void btnFilterSkill_Click(object sender, EventArgs e)
        {
            List<string> selectedSkills = new List<string>();
            foreach (var item in clbSkills.CheckedItems)
            {
                selectedSkills.Add(item.ToString());
            }

            if (selectedSkills.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một kỹ năng.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Tạo truy vấn động với các kỹ năng được chọn
                string query = "SELECT * FROM CVs WHERE ";
                List<string> conditions = new List<string>();
                SqlCommand cmd = new SqlCommand();
                for (int i = 0; i < selectedSkills.Count; i++)
                {
                    string paramName = "@Skill" + i;
                    conditions.Add($"Skills LIKE {paramName}");
                    cmd.Parameters.AddWithValue(paramName, "%" + selectedSkills[i] + "%");
                }

                query += string.Join(" OR ", conditions);
                cmd.CommandText = query;
                cmd.Connection = conn;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvCVList.DataSource = dt;

                // *** Cập nhật màu sắc ngay sau khi load dữ liệu ***
                UpdateRowColors();
            }
        }

        private void btnApproveCV_Click(object sender, EventArgs e)
        {
            if (dgvCVList.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dgvCVList.SelectedRows[0].Cells["ID"].Value);

                // Nếu là HR Chuyên Môn hoặc HR Kỹ Thuật → mở form chấm điểm
                if (Program.currentUserRole == "hr-chuyenmon" || Program.currentUserRole == "hr-kythuat")
                {

                    // ✅ Cập nhật trạng thái thành "Đang chấm"
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string updateStatus = "UPDATE CVs SET Status = @Status WHERE ID = @ID";
                        using (SqlCommand cmd = new SqlCommand(updateStatus, conn))
                        {
                            cmd.Parameters.AddWithValue("@Status", "Đang chấm");
                            cmd.Parameters.AddWithValue("@ID", selectedId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    ChamDiemCVForm chamDiemForm = new ChamDiemCVForm(selectedId, Program.currentUserRole, Program.currentUserName);
                    chamDiemForm.ShowDialog();

                    LoadCVList(); // cập nhật lại danh sách sau khi chấm
                    return;
                }

                // Nếu là admin → xử lý duyệt CV và nhập thông tin phỏng vấn
                string location = Microsoft.VisualBasic.Interaction.InputBox("Nhập địa điểm phỏng vấn:", "Xác nhận CV");
                if (string.IsNullOrWhiteSpace(location)) return;

                string dateTime = Microsoft.VisualBasic.Interaction.InputBox("Nhập ngày giờ phỏng vấn (dd/MM/yyyy HH:mm):", "Xác nhận CV");
                if (string.IsNullOrWhiteSpace(dateTime)) return;

                string feedback = $"CV đạt yêu cầu. Mời phỏng vấn tại {location} vào {dateTime}.";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = "UPDATE CVs SET Notification = @Feedback, Status = @Status WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Feedback", feedback);
                        cmd.Parameters.AddWithValue("@Status", "Approved");
                        cmd.Parameters.AddWithValue("@ID", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadCVList(); // Cập nhật lại danh sách
            }
            else
            {
                MessageBox.Show("Vui lòng chọn CV để chấm.");
            }
        }

        private void btnRejectCV_Click(object sender, EventArgs e)
        {
            if (dgvCVList.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dgvCVList.SelectedRows[0].Cells["ID"].Value);
                string feedback = "CV chưa đạt yêu cầu. Cảm ơn bạn đã ứng tuyển!";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = "UPDATE CVs SET Notification = @Feedback, Status = @Status WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Feedback", feedback);
                        cmd.Parameters.AddWithValue("@Status", "Rejected");
                        cmd.Parameters.AddWithValue("@ID", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadCVList(); // Cập nhật lại danh sách
                MessageBox.Show("Đã từ chối CV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn CV để từ chối.");
            }
        }

        private void btnPendingCV_Click(object sender, EventArgs e)
        {
            if (dgvCVList.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dgvCVList.SelectedRows[0].Cells["ID"].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    if (role == "hr-chuyenmon")
                    {
                        cmd.CommandText = @"UPDATE CVs 
                                    SET DiemChuyenMon = NULL,
                                        NhanXetChuyenMon = NULL,
                                        NguoiChamChuyenMon = NULL,
                                        Status = 'Pending',
                                        Notification = N'Chưa chấm'
                                    WHERE ID = @ID";
                    }
                    else if (role == "hr-kythuat")
                    {
                        cmd.CommandText = @"UPDATE CVs 
                                    SET DiemKyThuat = NULL,
                                        NhanXetKyThuat = NULL,
                                        NguoiChamKyThuat = NULL,
                                        Status = 'Pending',
                                        Notification = N'Chưa chấm'
                                    WHERE ID = @ID";
                    }
                    else // admin
                    {
                        cmd.CommandText = @"UPDATE CVs 
                                    SET Status = 'Pending',
                                        Notification = N'Chưa chấm'
                                    WHERE ID = @ID";
                    }

                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Đã xóa điểm số và nhận xét của bạn !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCVList(); // Nếu bạn có hàm này để refresh DataGridView
                    }
                    else
                    {
                        MessageBox.Show("Không thể cập nhật trạng thái CV!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một CV trong danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm2 main2Form = new MainForm2(username, role);
            main2Form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            StatisticsForm statisForm = new StatisticsForm(username, userId, this);
            statisForm.Show();
            this.Hide();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string selectedStatus = cboFilterStatus.SelectedItem.ToString();

            // Lấy DataTable từ DataGridView
            DataTable dt = (DataTable)dgvCVList.DataSource;
            if (dt == null) return;

            // Tạo bộ lọc
            string filter = "";
            if (selectedStatus == "Đạt yêu cầu")
                filter = "Notification LIKE '%Mời phỏng vấn%'";
            else if (selectedStatus == "Chờ duyệt")
                filter = "Notification LIKE '%Chờ duyệt%'";
            else if (selectedStatus == "Chưa đạt")
                filter = "Notification LIKE '%Chưa đạt%'";
            else if (selectedStatus == "Đang chấm")
                filter = "Notification LIKE '%Đang chấm%'";
            else if (selectedStatus == "Chưa chấm")
                filter = "Notification IS NULL OR Notification = 'Chưa chấm'";

            // Áp dụng bộ lọc
            DataView dv = dt.DefaultView;
            dv.RowFilter = filter;

            // Cập nhật lại màu sắc
            ApplyRowColors();
        }

        //////////////////////////////////////////////////////////////////////

        private void FilterCVList()
        {
            if (originalData == null) return;

            string selectedStatus = cboFilterStatus.SelectedItem?.ToString();

            if (selectedStatus == "Tất cả")
            {
                dgvCVList.DataSource = originalData.Copy();
            }
            else
            {
                DataView dv = new DataView(originalData);
                dv.RowFilter = $"Notification LIKE '%{selectedStatus}%'";
                dgvCVList.DataSource = dv.ToTable();
            }
        }

        private void lblGreeting_Click(object sender, EventArgs e)
        {

        }

        private void timerMarquee_Tick(object sender, EventArgs e)
        {
            originalGreeting = originalGreeting.Substring(1) + originalGreeting[0];
            lblGreeting.Text = originalGreeting;
        }

        private void btnXemDiemCV_Click(object sender, EventArgs e)
        {
            if (dgvCVList.SelectedRows.Count > 0)
            {
                int cvId = Convert.ToInt32(dgvCVList.SelectedRows[0].Cells["ID"].Value);

                // Admin xem điểm không cần role thật sự, chỉ cần truyền để hiển thị đủ thông tin
                ChamDiemCVForm form = new ChamDiemCVForm(cvId, role, username, true);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một CV để xem điểm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}
