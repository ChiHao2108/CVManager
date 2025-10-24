using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Excel = Microsoft.Office.Interop.Excel;


namespace CVManager
{
    public partial class StatisticsForm : Form
    {
        string connectionString = "Server=DESKTOP-BKDURLB\\MSSQLSERVER01;Database=CVManager;Integrated Security=True;";
        private string username;
        private int userId;
        private Form previousForm;  // 👈 dùng Form thay vì MainForm hay MainForm2


        public StatisticsForm(string username, int userId, Form previousForm)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.username = username;
            this.userId = userId;
            this.previousForm = previousForm;
        }

        private void StatisticsForm_Load(object sender, EventArgs e)
        {
            chartTypeComboBox.Items.AddRange(new string[] { "Tất cả", "Biểu đồ cột", "Biểu đồ đường", "Biểu đồ tròn", "Biểu đồ thanh" });
            chartTypeComboBox.SelectedIndex = 0; 
            chartTypeComboBox.SelectedIndexChanged += chartTypeComboBox_SelectedIndexChanged;

            LoadChartData();     
            LoadAgeChart();
            LoadSkillChart();
        }

        private void chartTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chartCVStats.Series.Count == 0 || chartProgrammingSkills.Series.Count == 0 || chartAge.Series.Count == 0 || chartToolsFrameworks.Series.Count == 0)
                return;

            // Lấy loại biểu đồ từ ComboBox
            string selectedType = chartTypeComboBox.SelectedItem.ToString();

            // Ánh xạ tên tiếng Việt sang giá trị Enum hợp lệ
            Dictionary<string, SeriesChartType> chartTypeMapping = new Dictionary<string, SeriesChartType>
    {
        { "Biểu đồ đường", SeriesChartType.Line },
        { "Biểu đồ cột", SeriesChartType.Column },
        { "Biểu đồ tròn", SeriesChartType.Pie },
        { "Biểu đồ khu vực", SeriesChartType.Area },
        { "Biểu đồ thanh", SeriesChartType.Bar }
    };

            // Nếu chọn "Tất cả", đặt lại biểu đồ về kiểu mặc định
            if (selectedType == "Tất cả")
            {
                ResetChartTypes();
                return;
            }

            // Kiểm tra xem loại biểu đồ có hợp lệ không
            if (!chartTypeMapping.ContainsKey(selectedType))
            {
                MessageBox.Show("Loại biểu đồ không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SeriesChartType chartType = chartTypeMapping[selectedType];

            // Cập nhật tất cả các biểu đồ theo loại đã chọn
            foreach (var chart in new[] { chartCVStats, chartProgrammingSkills, chartAge, chartToolsFrameworks })
            {
                foreach (var series in chart.Series)
                {
                    series.ChartType = chartType;
                }
                chart.Invalidate(); // Vẽ lại biểu đồ
            }
        }

        private void ResetChartTypes()
        {
            LoadChartData();
            LoadAgeChart();
            LoadSkillChart();
        }

        private void LoadChartData()
        {
            chartCVStats.Series.Clear(); // Xóa dữ liệu cũ
            chartCVStats.Titles.Clear(); // Xóa tiêu đề cũ

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
        SELECT 
            CASE 
                WHEN Status IS NULL OR Status = 'Pending' THEN N'Chưa chấm'
                WHEN Status = 'Approved' THEN N'Đạt yêu cầu'
                WHEN Status = 'Rejected' THEN N'Chưa đạt yêu cầu'
            END AS CVStatus,
            COUNT(*) AS CVCount 
        FROM CVs 
        GROUP BY 
            CASE 
                WHEN Status IS NULL OR Status = 'Pending' THEN N'Chưa chấm'
                WHEN Status = 'Approved' THEN N'Đạt yêu cầu'
                WHEN Status = 'Rejected' THEN N'Chưa đạt yêu cầu'
            END;";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ➤ Cấu hình biểu đồ
                chartCVStats.Titles.Add("Thống kê trạng thái CV");
                chartCVStats.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);

                Series series = new Series("Trạng thái CV chờ duyệt");
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true; // Hiển thị số lượng trên cột
                series.LabelForeColor = Color.Black; // Màu chữ

                // Chú thích "Đạt yêu cầu" (màu xanh)
                Series seriesDatYeuCau = new Series("DatYeuCau");
                seriesDatYeuCau.ChartType = SeriesChartType.Column;
                seriesDatYeuCau.IsValueShownAsLabel = true;
                seriesDatYeuCau.LabelForeColor = Color.Black;
                seriesDatYeuCau.Color = Color.Green;
                seriesDatYeuCau.LegendText = "Đạt yêu cầu";
                

                // Chú thích "Chưa đạt yêu cầu" (màu đỏ)
                Series seriesChuaDatYeuCau = new Series("ChuaDatYeuCau");
                seriesChuaDatYeuCau.ChartType = SeriesChartType.Column;
                seriesChuaDatYeuCau.IsValueShownAsLabel = true;
                seriesChuaDatYeuCau.LabelForeColor = Color.Black;
                seriesChuaDatYeuCau.Color = Color.Red;
                seriesChuaDatYeuCau.LegendText = "Chưa đạt yêu cầu";
                


                // Màu sắc cho từng trạng thái
                Dictionary<string, Color> statusColors = new Dictionary<string, Color>
                {
                    { "Chưa chấm", Color.FromArgb(52, 152, 219) },   // Xanh dương
                    { "Đạt yêu cầu", Color.FromArgb(39, 174, 96) },   // Xanh lá
                    { "Chưa đạt yêu cầu", Color.FromArgb(231, 76, 60) }    // Đỏ
                };


                // Định nghĩa thứ tự sắp xếp mong muốn
                List<string> statusOrder = new List<string> { "Chưa chấm", "Đạt yêu cầu", "Chưa đạt yêu cầu" };

                // Duyệt theo thứ tự đã định sẵn
                foreach (string status in statusOrder)
                {
                    DataRow[] rows = dt.Select($"CVStatus = '{status}'");
                    int count = rows.Length > 0 ? Convert.ToInt32(rows[0]["CVCount"]) : 0;

                    DataPoint point = new DataPoint();
                    point.SetValueXY(status, count);
                    point.Color = statusColors[status]; // Set màu tương ứng
                    point.Label = count.ToString(); // Hiển thị số lượng
                    series.Points.Add(point);
                }

                chartCVStats.Series.Add(series);
                chartCVStats.Series.Add(seriesDatYeuCau);
                chartCVStats.Series.Add(seriesChuaDatYeuCau);

                // ➤ Tùy chỉnh trục X và Y
                chartCVStats.ChartAreas[0].AxisX.Title = "Trạng thái CV";
                chartCVStats.ChartAreas[0].AxisY.Title = "Số lượng CV";
                chartCVStats.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 12, FontStyle.Bold);
                chartCVStats.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 12, FontStyle.Bold);

                // Bỏ lưới trục X và trục Y
                chartCVStats.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                chartCVStats.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
            }
        }


        private void LoadAgeChart()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        CASE 
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 20 AND 24 THEN '20-24'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 25 AND 29 THEN '25-29'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 30 AND 34 THEN '30-34'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 35 AND 39 THEN '35-39'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 40 AND 44 THEN '40-44'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 45 AND 49 THEN '45-49'
                            ELSE '50+' 
                        END AS AgeGroup, 
                        COUNT(*) AS Total 
                    FROM CVs 
                    GROUP BY 
                        CASE 
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 20 AND 24 THEN '20-24'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 25 AND 29 THEN '25-29'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 30 AND 34 THEN '30-34'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 35 AND 39 THEN '35-39'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 40 AND 44 THEN '40-44'
                            WHEN DATEDIFF(YEAR, BirthDate, GETDATE()) BETWEEN 45 AND 49 THEN '45-49'
                            ELSE '50+' 
                        END
                    ORDER BY AgeGroup;";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Xóa dữ liệu cũ của chart
                chartAge.Series.Clear();

                // Tạo series mới
                Series series = new Series("Số lượng ứng viên");
                series.ChartType = SeriesChartType.Column; // Biểu đồ cột

                foreach (DataRow row in dt.Rows)
                {
                    string ageGroup = row["AgeGroup"].ToString();
                    int total = Convert.ToInt32(row["Total"]);
                    series.Points.AddXY(ageGroup, total);
                }

                // ➤ Cấu hình tiêu đề biểu đồ
                chartAge.Titles.Add("Thống kê độ tuổi ứng tuyển");
                chartAge.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);

                // Thêm series vào chart
                chartAge.Series.Add(series); chartAge.ChartAreas[0].AxisX.Title = "Nhóm tuổi";
                chartAge.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 12, FontStyle.Bold);
                chartAge.ChartAreas[0].AxisY.Title = "Số lượng";
                chartAge.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 12, FontStyle.Bold);
                chartAge.ChartAreas[0].AxisX.Interval = 1;
                chartAge.Series[0].IsValueShownAsLabel = true; // Hiển thị giá trị trên cột

                // Bỏ lưới trục X và trục Y cho cả hai biểu đồ
                foreach (var chart in new[] { chartAge })
                {
                    chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false; // Tắt lưới dọc (trục X)
                    chart.ChartAreas[0].AxisY.MajorGrid.Enabled = false; // Tắt lưới ngang (trục Y)
                }
            }
        }

        private void LoadSkillChart()
        {
            chartProgrammingSkills.Series.Clear();
            chartProgrammingSkills.Titles.Clear();
            chartToolsFrameworks.Series.Clear();
            chartToolsFrameworks.Titles.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
    WITH SkillCounts AS (
        SELECT value AS Skill, COUNT(*) AS Total
        FROM CVs
        CROSS APPLY STRING_SPLIT(Skills, ',')
        GROUP BY value
    )
    SELECT Skill, Total FROM SkillCounts ORDER BY Total DESC;";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu kỹ năng để hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Danh sách kỹ năng lập trình
                string[] programmingSkills = {
            "HTML/CSS", "JavaScript", "Java", "PHP", "Python", "C", "C++", "C#",
            "Kotlin", "Swift", "Ruby", "MySQL", "MongoDB", "Redis", "Oracle"
        };

                // Danh sách công cụ & framework
                string[] toolsFrameworks = {
            "React.js", "Angular", "Laravel", "ASP.NET", "Flutter", "Unity", "WinForms",
            "VS Code", "Eclipse", "PyCharm", "Android Studio"
        };

                // Tạo Series cho hai biểu đồ
                Series seriesProgramming = new Series("Ngôn ngữ lập trình & Database");
                seriesProgramming.ChartType = SeriesChartType.Pie;
                seriesProgramming.IsValueShownAsLabel = true;
                seriesProgramming["PieLabelStyle"] = "Inside"; // Hiển thị nhãn bên ngoài
                seriesProgramming["PieStartAngle"] = "270"; // Góc bắt đầu

                Series seriesTools = new Series("Công cụ & Framework");
                seriesTools.ChartType = SeriesChartType.Pie;
                seriesTools.IsValueShownAsLabel = true;
                seriesTools["PieLabelStyle"] = "Inside"; // Hiển thị nhãn bên ngoài
                seriesTools["PieStartAngle"] = "270"; // Góc bắt đầu

                // Thêm dữ liệu vào từng biểu đồ
                foreach (DataRow row in dt.Rows)
                {
                    string skill = row["Skill"].ToString().Trim();
                    int count = Convert.ToInt32(row["Total"]);

                    if (programmingSkills.Contains(skill))
                    {
                        seriesProgramming.Points.AddXY(skill, count);
                    }
                    else if (toolsFrameworks.Contains(skill))
                    {
                        seriesTools.Points.AddXY(skill, count);
                    }
                }

                // Thêm series vào biểu đồ tương ứng
                chartProgrammingSkills.Series.Add(seriesProgramming);
                chartToolsFrameworks.Series.Add(seriesTools);

                // Cấu hình tiêu đề biểu đồ
                chartProgrammingSkills.Titles.Add("Thống kê Ngôn ngữ lập trình & Database");
                chartProgrammingSkills.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
                chartProgrammingSkills.ChartAreas[0].AxisX.Interval = 1;



                chartToolsFrameworks.Titles.Add("Thống kê Công cụ & Framework");
                chartToolsFrameworks.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
                chartToolsFrameworks.ChartAreas[0].AxisX.Interval = 1;


                // Bỏ lưới trục X và trục Y cho cả hai biểu đồ
                foreach (var chart in new[] { chartProgrammingSkills, chartToolsFrameworks })
                {
                    chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false; // Tắt lưới dọc (trục X)
                    chart.ChartAreas[0].AxisY.MajorGrid.Enabled = false; // Tắt lưới ngang (trục Y)
                }

            }
        }

        private void ExportToExcel()
        {
            try
            {
                // Tạo ứng dụng Excel
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = true;
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

                int row = 1;
                Excel.Range titleRange;

                // Xuất dữ liệu biểu đồ số lượng CV
                worksheet.Cells[row, 1] = "Thống kê số lượng CV theo tháng";
                titleRange = worksheet.Range[worksheet.Cells[row, 1], worksheet.Cells[row, 2]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                row++;

                worksheet.Cells[row, 1] = "Tháng";
                worksheet.Cells[row, 2] = "Số lượng CV";
                worksheet.Range["A" + row, "B" + row].Font.Bold = true;
                row++;

                if (chartCVStats.Series.Count > 0)
                {
                    for (int i = 0; i < chartCVStats.Series[0].Points.Count; i++)
                    {
                        worksheet.Cells[row + i, 1] = chartCVStats.Series[0].Points[i].AxisLabel;
                        worksheet.Cells[row + i, 2] = chartCVStats.Series[0].Points[i].YValues[0];
                    }
                    row += chartCVStats.Series[0].Points.Count + 2;
                }

                // Xuất dữ liệu biểu đồ kỹ năng phổ biến
                worksheet.Cells[row, 1] = "Thống kê kỹ năng phổ biến";
                titleRange = worksheet.Range[worksheet.Cells[row, 1], worksheet.Cells[row, 2]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                row++;

                worksheet.Cells[row, 1] = "Kỹ năng";
                worksheet.Cells[row, 2] = "Số lượng";
                worksheet.Range["A" + row, "B" + row].Font.Bold = true;
                row++;

                if (chartProgrammingSkills.Series.Count > 0)
                {
                    for (int i = 0; i < chartProgrammingSkills.Series[0].Points.Count; i++)
                    {
                        worksheet.Cells[row + i, 1] = chartProgrammingSkills.Series[0].Points[i].AxisLabel;
                        worksheet.Cells[row + i, 2] = chartProgrammingSkills.Series[0].Points[i].YValues[0];
                    }
                    row += chartProgrammingSkills.Series[0].Points.Count + 2;
                }

                // Xuất dữ liệu biểu đồ Công cụ & Frameworks
                worksheet.Cells[row, 1] = "Thống kê Công cụ & Frameworks";
                titleRange = worksheet.Range[worksheet.Cells[row, 1], worksheet.Cells[row, 2]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                row++;

                worksheet.Cells[row, 1] = "Công cụ & Framework";
                worksheet.Cells[row, 2] = "Số lượng";
                worksheet.Range["A" + row, "B" + row].Font.Bold = true;
                row++;

                if (chartToolsFrameworks.Series.Count > 0)
                {
                    for (int i = 0; i < chartToolsFrameworks.Series[0].Points.Count; i++)
                    {
                        worksheet.Cells[row + i, 1] = chartToolsFrameworks.Series[0].Points[i].AxisLabel;
                        worksheet.Cells[row + i, 2] = chartToolsFrameworks.Series[0].Points[i].YValues[0];
                    }
                    row += chartToolsFrameworks.Series[0].Points.Count + 2;
                }

                // Xuất dữ liệu biểu đồ độ tuổi ứng viên
                worksheet.Cells[row, 1] = "Thống kê độ tuổi ứng viên";
                titleRange = worksheet.Range[worksheet.Cells[row, 1], worksheet.Cells[row, 2]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                row++;

                worksheet.Cells[row, 1] = "Độ tuổi";
                worksheet.Cells[row, 2] = "Số lượng";
                worksheet.Range["A" + row, "B" + row].Font.Bold = true;
                row++;

                if (chartAge.Series.Count > 0)
                {
                    for (int i = 0; i < chartAge.Series[0].Points.Count; i++)
                    {
                        worksheet.Cells[row + i, 1] = chartAge.Series[0].Points[i].AxisLabel;
                        worksheet.Cells[row + i, 2] = chartAge.Series[0].Points[i].YValues[0];
                    }
                    row += chartAge.Series[0].Points.Count + 2;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Columns.AutoFit();

                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide();  // Ẩn StatisticsForm
            previousForm.Show(); // 👈 quay lại đúng form đã gọi nó
        }

        //////////////////////////////////////////////////////////////////////

    }
}
