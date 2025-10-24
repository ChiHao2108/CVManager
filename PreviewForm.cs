using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;
using iTextSharp.text;
using iTextSharp.text.pdf;
using DrawingImage = System.Drawing.Image;
using PdfImage = iTextSharp.text.Image; // Định nghĩa alias cho iTextSharp.text.Image
using SystemImage = System.Drawing.Image;
using System.Drawing.Imaging;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace CVManager
{
    public partial class PreviewForm : Form
    {

        public string connectionString = "Server=DESKTOP-BKDURLB\\MSSQLSERVER01; Database=CVManager; Integrated Security=True;";
        public int selectedID;
        public string avatarPath = ""; // Thêm biến avatarPath toàn cục
        private List<string> selectedSkills = new List<string>();

        public PreviewForm()
        {
            InitializeComponent();
            InitializeSkills();

        }

        public PreviewForm(int id)
        {
            InitializeComponent();
            selectedID = id;
            InitializeSkills();
            LoadCVData();
        }

        public PreviewForm(List<string> skills)
        {
            InitializeComponent();
            selectedSkills = skills;
        }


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

        private void PreviewForm_Load(object sender, EventArgs e)
        {

            // Danh sách kỹ năng lập trình & CSDL
            string[] programmingSkills = { "HTML/CSS", "JavaScript", "Java", "PHP", "Python", "C", "C++", "C#",
                                   "Kotlin", "Swift", "Ruby", "MySQL", "MongoDB", "Redis", "Oracle" };

            // Danh sách công cụ & framework
            string[] toolsFrameworks = { "React.js", "Angular", "Laravel", "ASP.NET", "Flutter", "Unity", "WinForms",
                                 "VS Code", "Eclipse", "PyCharm", "Android Studio" };

            dtpBirthDate.Enabled = false;

            foreach (CheckBox chk in groupProgrammingSkills.Controls.OfType<CheckBox>())
            {
                chk.Enabled = false; // Checkbox bị khóa, không thể nhấn
            }
            foreach (CheckBox chk in groupToolsFrameworks.Controls.OfType<CheckBox>())
            {
                chk.Enabled = false;
            }

            // Đánh dấu các checkbox theo danh sách selectedSkills
            foreach (Control ctrl in groupProgrammingSkills.Controls)
            {
                if (ctrl is CheckBox chk && selectedSkills.Contains(chk.Text))
                {
                    chk.Checked = true;
                }
            }

            foreach (Control ctrl in groupToolsFrameworks.Controls)
            {
                if (ctrl is CheckBox chk && selectedSkills.Contains(chk.Text))
                {
                    chk.Checked = true;
                }
            }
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
                            lblFullName.Text = reader["FullName"].ToString();
                            dtpBirthDate.Value = Convert.ToDateTime(reader["BirthDate"]);
                            lblEmail.Text = reader["Email"].ToString();
                            lblPhone.Text = reader["Phone"].ToString();
                            lblLinkedIn.Text = reader["LinkedIn"].ToString();
                            lblGitHub.Text = reader["GitHub"].ToString();
                            lblFacebook.Text = reader["Facebook"].ToString();
                            lblZalo.Text = reader["Zalo"].ToString();
                            lblCareerObjective.Text = reader["CareerObjective"].ToString();
                            lblEducation.Text = reader["Education"].ToString();
                            lblCertifications.Text = reader["Certifications"].ToString();
                            lblProjects.Text = reader["Projects"].ToString();
                            lblExperience.Text = reader["Experience"].ToString();
                            avatarPath = reader["Avatar"].ToString();

                            if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                                picAvatar.Image = SystemImage.FromFile(avatarPath);
                            else
                                picAvatar.Image = null;

                            SetCheckedSkills(reader["Skills"].ToString());

                            // Căn lưới kỹ năng được chọn
                            DisplaySelectedSkillsInGrid(groupProgrammingSkills, 3);    // 5 dòng mỗi cột
                            DisplaySelectedSkillsInGrid(groupToolsFrameworks, 3);
                        }
                    }
                }
            }
        }   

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
                            lblFullName.Text = reader["FullName"].ToString();
                            dtpBirthDate.Value = Convert.ToDateTime(reader["BirthDate"]);
                            lblEmail.Text = reader["Email"].ToString();
                            lblPhone.Text = reader["Phone"].ToString();
                            lblLinkedIn.Text = reader["LinkedIn"].ToString();
                            lblGitHub.Text = reader["GitHub"].ToString();
                            lblFacebook.Text = reader["Facebook"].ToString();
                            lblZalo.Text = reader["Zalo"].ToString();
                            lblCareerObjective.Text = reader["CareerObjective"].ToString();
                            lblEducation.Text = reader["Education"].ToString();
                            lblCertifications.Text = reader["Certifications"].ToString();
                            lblProjects.Text = reader["Projects"].ToString();
                            lblExperience.Text = reader["Experience"].ToString();
                            avatarPath = reader["Avatar"].ToString();

                            if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                                picAvatar.Image = DrawingImage.FromFile(avatarPath);

                            // 👉 Load danh sách kỹ năng từ database
                            string skills = reader["Skills"].ToString();
                            SetCheckedSkills(groupProgrammingSkills, skills);
                            SetCheckedSkills(groupToolsFrameworks, skills);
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

        private string GetCheckboxValue(CheckBox chk)
        {
            return chk.Checked ? "✔" : "✘";  // Sử dụng biểu tượng tick hoặc x
        }

        private string GetSelectedSkills(GroupBox groupBox)
        {
            List<string> selectedSkills = new List<string>();

            foreach (Control control in groupBox.Controls)
            {
                if (control is CheckBox checkBox && checkBox.Checked)
                {
                    selectedSkills.Add(checkBox.Text);
                }
            }

            return string.Join(", ", selectedSkills);
        }

        private string GetSelectedSkills()
        {
            List<string> skills = new List<string>();

            foreach (CheckBox chk in groupProgrammingSkills.Controls.OfType<CheckBox>())
            {
                if (chk.Checked)
                {
                    skills.Add("✓ " + chk.Text);
                }
            }

            foreach (CheckBox chk in groupToolsFrameworks.Controls.OfType<CheckBox>())
            {
                if (chk.Checked)
                {
                    skills.Add("✓ " + chk.Text);
                }
            }

            return skills.Count > 0 ? string.Join("\n", skills) : "Không có kỹ năng nào được chọn.";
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

        private void SetCheckedSkills(GroupBox groupBox, string skills)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = skills.Contains(checkBox.Text);
                    checkBox.Enabled = false; // ❌ Không cho phép chỉnh sửa
                }
            }
        }

        private void SetCheckedSkills(string skills)
        {
            string[] skillArray = skills.Split(new[] { ",", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                                        .Select(s => s.Trim().Replace("✓ ", ""))
                                        .ToArray();

            // Clear vị trí hiện tại
            int xStart = 10, yStart = 20, rowHeight = 30;
            int currentYProg = yStart;
            int currentYTool = yStart;

            // Căn trái groupProgrammingSkills
            foreach (CheckBox chk in groupProgrammingSkills.Controls.OfType<CheckBox>())
            {
                if (skillArray.Contains(chk.Text))
                {
                    chk.Visible = true;
                    chk.Checked = true;
                    chk.Enabled = false;

                    chk.Location = new Point(xStart, currentYProg);
                    currentYProg += rowHeight;
                }
                else
                {
                    chk.Visible = false;
                }
            }

            // Căn trái groupToolsFrameworks
            foreach (CheckBox chk in groupToolsFrameworks.Controls.OfType<CheckBox>())
            {
                if (skillArray.Contains(chk.Text))
                {
                    chk.Visible = true;
                    chk.Checked = true;
                    chk.Enabled = false;

                    chk.Location = new Point(xStart, currentYTool);
                    currentYTool += rowHeight;
                }
                else
                {
                    chk.Visible = false;
                }
            }
        }

        private void DisplaySelectedSkillsInGrid(GroupBox groupBox, int rowsPerColumn)
        {
            var selectedCheckboxes = groupBox.Controls.OfType<CheckBox>()
                                          .Where(chk => chk.Checked)
                                          .ToList();

            int colWidth = 99;  // khoảng cách giữa các cột
            int rowHeight = 33;  // khoảng cách giữa các hàng
            int startX = 10, startY = 20;

            int col = 0, row = 0;

            foreach (var chk in groupBox.Controls.OfType<CheckBox>())
            {
                chk.Visible = false; // ẩn tất cả
            }

            foreach (var chk in selectedCheckboxes)
            {
                int x = startX + col * colWidth;
                int y = startY + row * rowHeight;

                chk.Location = new Point(x, y);
                chk.Visible = true;
                chk.Enabled = false;

                row++;
                if (row >= rowsPerColumn)
                {
                    row = 0;
                    col++;
                }
            }
        }


        ///////// Khúc này là Hàm xử lý định dạng cho xuất file word

        private void AddParagraph(Word.Document doc, string text, float fontSize, bool bold,  Word.WdParagraphAlignment alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft, string fontName = "Arial", float spacingAfter = 6)
        {
            Word.Paragraph para = doc.Paragraphs.Add();
            para.Range.Text = text;
            para.Range.Font.Size = fontSize;
            para.Range.Font.Bold = bold ? 1 : 0;
            para.Range.Font.Name = fontName;
            para.Alignment = alignment;
            para.Format.SpaceAfter = spacingAfter;
            para.Range.InsertParagraphAfter();
        }


        private void AddInfoLine(Word.Document doc, string label, string value)
        {
            Word.Paragraph para = doc.Paragraphs.Add();
            Word.Range range = para.Range;

            range.Font.Name = "Arial";
            range.Font.Size = 12;
            range.Font.Bold = 1;
            range.Text = label;

            range.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
            range.Font.Bold = 0;
            range.InsertAfter(value);

            para.Format.SpaceAfter = 4;
            para.Range.InsertParagraphAfter();
        }


        private void AddSectionTitle(Word.Document doc, string title)
        {
            AddParagraph(doc, title, 16, true, Word.WdParagraphAlignment.wdAlignParagraphLeft, "Arial", 8);
        }


        private void AddContentText(Word.Document doc, string text)
        {
            AddParagraph(doc, text, 12, false, Word.WdParagraphAlignment.wdAlignParagraphLeft, "Arial", 10);
        }


        private void AddSpacing(Word.Document doc)
        {
            Word.Paragraph para = doc.Paragraphs.Add();
            para.Range.Text = "";
            para.Format.SpaceAfter = 10;
            para.Range.InsertParagraphAfter();
        }

        private void ExportToDOCX(string filePath)
        {
            try
            {
                Word.Application wordApp = new Word.Application();
                Word.Document doc = wordApp.Documents.Add();

                // Cấu hình trang
                doc.PageSetup.TopMargin = wordApp.CentimetersToPoints(2);
                doc.PageSetup.BottomMargin = wordApp.CentimetersToPoints(2);
                doc.PageSetup.LeftMargin = wordApp.CentimetersToPoints(2.5f);
                doc.PageSetup.RightMargin = wordApp.CentimetersToPoints(2.5f);

                // Tiêu đề CV
                AddParagraph(doc, "📄 CV CÁ NHÂN", 20, true, Word.WdParagraphAlignment.wdAlignParagraphCenter, "Arial Black", 12);

                // Chèn ảnh đại diện (nếu có)
                if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                {
                    Word.Paragraph imgPara = doc.Paragraphs.Add();
                    Word.InlineShape pic = imgPara.Range.InlineShapes.AddPicture(avatarPath);
                    pic.Width = 100;
                    pic.Height = 100;
                    imgPara.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    imgPara.Range.InsertParagraphAfter();
                }

                // Họ tên
                AddParagraph(doc, "👤 " + lblFullName.Text, 16, true, Word.WdParagraphAlignment.wdAlignParagraphCenter, "Arial", 10);

                // Thông tin cá nhân
                AddInfoLine(doc, "📅 Ngày sinh: ", dtpBirthDate.Value.ToShortDateString());
                AddInfoLine(doc, "✉ Email: ", lblEmail.Text);
                AddInfoLine(doc, "📞 Số điện thoại: ", lblPhone.Text);
                AddInfoLine(doc, "🔗 LinkedIn: ", lblLinkedIn.Text);
                AddInfoLine(doc, "🐱 GitHub: ", lblGitHub.Text);
                AddInfoLine(doc, "📘 Facebook: ", lblFacebook.Text);
                AddInfoLine(doc, "📱 Zalo: ", lblZalo.Text);

                AddSpacing(doc); // Khoảng trắng

                // Các mục lớn – có tiêu đề và nội dung
                AddSectionTitle(doc, "🚀 MỤC TIÊU NGHỀ NGHIỆP");
                AddContentText(doc, lblCareerObjective.Text);

                AddSectionTitle(doc, "🎓 HỌC VẤN");
                AddContentText(doc, lblEducation.Text);

                AddSectionTitle(doc, "💼 KINH NGHIỆM LÀM VIỆC");
                AddContentText(doc, lblExperience.Text);

                AddSectionTitle(doc, "📌 DỰ ÁN");
                AddContentText(doc, lblProjects.Text);

                AddSectionTitle(doc, "📜 CHỨNG CHỈ");
                AddContentText(doc, lblCertifications.Text);

                // Thêm phần kỹ năng
                AddSectionTitle(doc, "💡 KỸ NĂNG");

                string programmingSkills = GetSelectedSkills(groupProgrammingSkills);
                string toolsFrameworks = GetSelectedSkills(groupToolsFrameworks);

                // Tạo phần "Kỹ năng lập trình" in đậm
                Word.Paragraph programmingSkillsTitle = doc.Paragraphs.Add();
                programmingSkillsTitle.Range.Text = "Kỹ năng lập trình: ";
                programmingSkillsTitle.Range.Bold = 1; // In đậm phần tiêu đề
                programmingSkillsTitle.Range.InsertParagraphAfter();

                // Thêm kỹ năng lập trình ở dạng thường
                Word.Paragraph programmingSkillsPara = doc.Paragraphs.Add();
                programmingSkillsPara.Range.Text = programmingSkills;
                programmingSkillsPara.Range.Bold = 0; // Đảm bảo không in đậm phần này
                programmingSkillsPara.Range.InsertParagraphAfter();

                // Tạo phần "Công cụ & Frameworks" in đậm
                Word.Paragraph toolsFrameworksTitle = doc.Paragraphs.Add();
                toolsFrameworksTitle.Range.Text = "Công cụ & Frameworks: ";
                toolsFrameworksTitle.Range.Bold = 1; // In đậm phần tiêu đề
                toolsFrameworksTitle.Range.InsertParagraphAfter();

                // Thêm công cụ & frameworks ở dạng thường
                Word.Paragraph toolsFrameworksPara = doc.Paragraphs.Add();
                toolsFrameworksPara.Range.Text = toolsFrameworks;
                programmingSkillsPara.Range.Bold = 0; // Đảm bảo không in đậm phần này
                toolsFrameworksPara.Range.InsertParagraphAfter();


                // Lưu file DOCX
                doc.SaveAs2(filePath);
                doc.Close();
                wordApp.Quit();

                MessageBox.Show("Xuất file DOCX thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất DOCX: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        ///////// Khúc này là xử lý định dạng cho file pdf
        private void AddSectionToPDF(Document doc, string sectionTitle, string content, iTextSharp.text.Font sectionFont, iTextSharp.text.Font textFont)
        {
            doc.Add(new Paragraph(sectionTitle, sectionFont));
            doc.Add(new Paragraph(content, textFont));
            doc.Add(new Paragraph("\n"));

            Paragraph section = new Paragraph(sectionTitle, sectionFont)
            {
                SpacingBefore = 10,
                SpacingAfter = 5
            };
            doc.Add(section);

            Paragraph paragraph = new Paragraph(content, textFont)
            {
                SpacingAfter = 10
            };
            doc.Add(paragraph);
        }

        private Bitmap CaptureForm()
        {
            Bitmap bitmap = new Bitmap(this.Width, this.Height);
            this.DrawToBitmap(bitmap, new System.Drawing.Rectangle(0, 0, this.Width, this.Height));
            return bitmap;
        }

        private Bitmap CapturePreviewForm()
        {
            // Ẩn thanh tiêu đề
            FormBorderStyle oldStyle = this.FormBorderStyle;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Refresh();

            // Đợi một chút để form cập nhật lại giao diện
            System.Threading.Thread.Sleep(200);

            // Chụp ảnh form (dùng System.Drawing.Rectangle)
            Bitmap bmp = new Bitmap(this.Width, this.Height);
            bmp.SetResolution(300, 300); // Tăng chất lượng ảnh
            this.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, this.Width, this.Height));

            // Khôi phục lại thanh tiêu đề
            this.FormBorderStyle = oldStyle;
            this.WindowState = FormWindowState.Normal;

            return bmp;
        }

        private void ExportToPDF(string filePath)
        {

            // 1️⃣ Ẩn các nút
            btnExportPDF.Visible = false;
            btnExportDOCX.Visible = false;
            btnCancel.Visible = false;

            // 2️⃣ Xuất PDF (Print hoặc chụp form)
            ExportToPDF("CV.pdf");

            // 3️⃣ Hiện lại các nút
            btnExportPDF.Visible = true;
            btnExportDOCX.Visible = true;
            btnCancel.Visible = true;

            try
            {

                Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                // Sử dụng BaseFont hỗ trợ Unicode (hiển thị dấu ✓)
                BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                // 🔹 Chỉ định rõ Font của iTextSharp
                iTextSharp.text.Font titleFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 18, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font sectionFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, iTextSharp.text.Font.BOLD, BaseColor.BLUE);
                iTextSharp.text.Font textFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.NORMAL);

                // 🔹 Tiêu đề CV
                Paragraph title = new Paragraph("CV CÁ NHÂN", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20;
                doc.Add(title);

                // 🔹 Chèn ảnh đại diện nếu có
                if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
                {
                    PdfImage avatar = PdfImage.GetInstance(avatarPath); // Sử dụng alias PdfImage
                    avatar.ScaleToFit(120f, 120f);
                    avatar.Alignment = Element.ALIGN_CENTER;
                    doc.Add(avatar);
                    doc.Add(new Paragraph("\n"));
                }

                // 🔹 Thêm thông tin cá nhân
                doc.Add(new Paragraph("Họ và Tên: " + lblFullName.Text, textFont));
                doc.Add(new Paragraph("Ngày sinh: " + dtpBirthDate.Value.ToShortDateString(), textFont));
                doc.Add(new Paragraph("Email: " + lblEmail.Text, textFont));
                doc.Add(new Paragraph("Số điện thoại: " + lblPhone.Text, textFont));
                doc.Add(new Paragraph("LinkedIn: " + lblLinkedIn.Text, textFont));
                doc.Add(new Paragraph("GitHub: " + lblGitHub.Text, textFont));
                doc.Add(new Paragraph("Facebook: " + lblFacebook.Text, textFont));
                doc.Add(new Paragraph("Zalo: " + lblZalo.Text, textFont));
                doc.Add(new Paragraph("\n"));



                string selectedSkills = GetSelectedSkills();
                AddSectionToPDF(doc, "Kỹ năng:", selectedSkills, sectionFont, textFont);



                // 🔹 Thêm các phần nội dung
                AddSectionToPDF(doc, "📌 Mục tiêu nghề nghiệp", lblCareerObjective.Text, sectionFont, textFont);
                AddSectionToPDF(doc, "🎓 Học vấn", lblEducation.Text, sectionFont, textFont);
                AddSectionToPDF(doc, "💼 Kinh nghiệm làm việc", lblExperience.Text, sectionFont, textFont);
                AddSectionToPDF(doc, "🚀 Dự án", lblProjects.Text, sectionFont, textFont);
                AddSectionToPDF(doc, "📜 Chứng chỉ", lblCertifications.Text, sectionFont, textFont);

                doc.Close();

                MessageBox.Show("Xuất file PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //////////////////////////////////////////////////////////////////////

        private async void btnExportPDF_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF File|*.pdf";
                sfd.FileName = "CV_Preview.pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string imagePath = Path.Combine(Path.GetTempPath(), "CV_Preview.png");

                    // Ẩn các nút để tránh xuất hiện trong ảnh chụp
                    btnExportPDF.Visible = false;
                    btnExportDOCX.Visible = false;
                    btnCancel.Visible = false;

                    // Cập nhật lại giao diện trước khi chụp
                    this.Refresh();
                    await Task.Delay(200); // Chờ form cập nhật hoàn toàn

                    // Chụp ảnh form (đã bỏ thanh tiêu đề)
                    Bitmap img = CapturePreviewForm();
                    img.Save(imagePath, ImageFormat.Png);

                    // Hiện lại các nút sau khi chụp xong
                    btnExportPDF.Visible = true;
                    btnExportDOCX.Visible = true;
                    btnCancel.Visible = true;

                    // Xuất ảnh sang PDF
                    Document doc = new Document(PageSize.A4);
                    PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                    doc.Open();
                    iTextSharp.text.Image pdfImage = iTextSharp.text.Image.GetInstance(imagePath);
                    pdfImage.ScaleToFit(doc.PageSize.Width - 20, doc.PageSize.Height - 20);
                    doc.Add(pdfImage);
                    doc.Close();

                    MessageBox.Show("Xuất PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnExportDOCX_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Word Document (*.docx)|*.docx";
            saveFileDialog.FileName = "CV_" + lblFullName.Text + ".docx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ExportToDOCX(saveFileDialog.FileName);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                avatarPath = ofd.FileName;
                picAvatar.Image = DrawingImage.FromFile(avatarPath);
            }
        }

        private void btnSaveAsImage_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png";
                sfd.FileName = "CV_Preview.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap img = CaptureForm();
                    img.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show("Đã lưu ảnh CV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Server=DESKTOP-BKDURLB\\MSSQLSERVER01; Database=CVManager; Integrated Security=True;"))
                {
                    conn.Open();
                    string query = @"
                UPDATE CVs 
                SET FullName = @FullName, 
                    BirthDate = @BirthDate, 
                    Email = @Email, 
                    Phone = @Phone, 
                    LinkedIn = @LinkedIn, 
                    GitHub = @GitHub, 
                    Facebook = @Facebook, 
                    Zalo = @Zalo, 
                    CareerObjective = @CareerObjective, 
                    Education = @Education, 
                    Experience = @Experience, 
                    Projects = @Projects, 
                    Certifications = @Certifications 
                WHERE ID = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedID);
                        cmd.Parameters.AddWithValue("@FullName", lblFullName.Text);
                        cmd.Parameters.AddWithValue("@BirthDate", dtpBirthDate.Value);
                        cmd.Parameters.AddWithValue("@Email", lblEmail.Text);
                        cmd.Parameters.AddWithValue("@Phone", lblPhone.Text);
                        cmd.Parameters.AddWithValue("@LinkedIn", lblLinkedIn.Text);
                        cmd.Parameters.AddWithValue("@GitHub", lblGitHub.Text);
                        cmd.Parameters.AddWithValue("@Facebook", lblFacebook.Text);
                        cmd.Parameters.AddWithValue("@Zalo", lblZalo.Text);
                        cmd.Parameters.AddWithValue("@CareerObjective", lblCareerObjective.Text);
                        cmd.Parameters.AddWithValue("@Education", lblEducation.Text);
                        cmd.Parameters.AddWithValue("@Experience", lblExperience.Text);
                        cmd.Parameters.AddWithValue("@Projects", lblProjects.Text);
                        cmd.Parameters.AddWithValue("@Certifications", lblCertifications.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật CV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không có dữ liệu nào được cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật CV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Đặt DialogResult để form chính biết không thay đổi gì
            this.Close();
        }

    }
}
