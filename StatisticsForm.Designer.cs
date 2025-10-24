namespace CVManager
{
    partial class StatisticsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartCVStats = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.chartTypeComboBox = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.chartToolsFrameworks = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnThoat = new System.Windows.Forms.Button();
            this.chartAge = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnExport = new System.Windows.Forms.Button();
            this.chartProgrammingSkills = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartCVStats)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartToolsFrameworks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartProgrammingSkills)).BeginInit();
            this.SuspendLayout();
            // 
            // chartCVStats
            // 
            chartArea1.Name = "ChartArea1";
            this.chartCVStats.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartCVStats.Legends.Add(legend1);
            this.chartCVStats.Location = new System.Drawing.Point(13, 30);
            this.chartCVStats.Name = "chartCVStats";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartCVStats.Series.Add(series1);
            this.chartCVStats.Size = new System.Drawing.Size(900, 400);
            this.chartCVStats.TabIndex = 3;
            this.chartCVStats.Text = "chart1";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(759, 366);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1900, 65);
            this.panel1.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(797, 58);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thống kê dữ liệu  DevPortfolio Pro ";
            // 
            // chartTypeComboBox
            // 
            this.chartTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.chartTypeComboBox.FormattingEnabled = true;
            this.chartTypeComboBox.Location = new System.Drawing.Point(13, 0);
            this.chartTypeComboBox.Name = "chartTypeComboBox";
            this.chartTypeComboBox.Size = new System.Drawing.Size(306, 24);
            this.chartTypeComboBox.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.chartToolsFrameworks);
            this.panel2.Controls.Add(this.btnThoat);
            this.panel2.Controls.Add(this.chartAge);
            this.panel2.Controls.Add(this.btnExport);
            this.panel2.Controls.Add(this.chartTypeComboBox);
            this.panel2.Controls.Add(this.chartProgrammingSkills);
            this.panel2.Controls.Add(this.chartCVStats);
            this.panel2.Location = new System.Drawing.Point(12, 73);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1900, 1100);
            this.panel2.TabIndex = 8;
            // 
            // chartToolsFrameworks
            // 
            chartArea2.Name = "ChartArea1";
            this.chartToolsFrameworks.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartToolsFrameworks.Legends.Add(legend2);
            this.chartToolsFrameworks.Location = new System.Drawing.Point(919, 436);
            this.chartToolsFrameworks.Name = "chartToolsFrameworks";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartToolsFrameworks.Series.Add(series2);
            this.chartToolsFrameworks.Size = new System.Drawing.Size(900, 400);
            this.chartToolsFrameworks.TabIndex = 7;
            this.chartToolsFrameworks.Text = "chart1";
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.Red;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(1619, 842);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(200, 60);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Quay lại";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // chartAge
            // 
            chartArea3.Name = "ChartArea1";
            this.chartAge.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartAge.Legends.Add(legend3);
            this.chartAge.Location = new System.Drawing.Point(13, 436);
            this.chartAge.Name = "chartAge";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartAge.Series.Add(series3);
            this.chartAge.Size = new System.Drawing.Size(900, 400);
            this.chartAge.TabIndex = 5;
            this.chartAge.Text = "chart1";
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.Green;
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(1413, 842);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(200, 60);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "Xuất file excel";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // chartProgrammingSkills
            // 
            chartArea4.Name = "ChartArea1";
            this.chartProgrammingSkills.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartProgrammingSkills.Legends.Add(legend4);
            this.chartProgrammingSkills.Location = new System.Drawing.Point(919, 30);
            this.chartProgrammingSkills.Name = "chartProgrammingSkills";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chartProgrammingSkills.Series.Add(series4);
            this.chartProgrammingSkills.Size = new System.Drawing.Size(900, 400);
            this.chartProgrammingSkills.TabIndex = 4;
            this.chartProgrammingSkills.Text = "chart1";
            // 
            // StatisticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button1);
            this.Name = "StatisticsForm";
            this.Text = "StatisticsForm";
            this.Load += new System.EventHandler(this.StatisticsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartCVStats)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartToolsFrameworks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartProgrammingSkills)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCVStats;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox chartTypeComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProgrammingSkills;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAge;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartToolsFrameworks;
    }
}