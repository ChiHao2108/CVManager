namespace CVManager
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvCVList = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPrintPreview = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefreshList = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnPendingCV = new System.Windows.Forms.Button();
            this.btnRejectCV = new System.Windows.Forms.Button();
            this.btnApproveCV = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblGreeting = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnCreateCV = new System.Windows.Forms.Button();
            this.clbSkills = new System.Windows.Forms.CheckedListBox();
            this.btnFilterSkill = new System.Windows.Forms.Button();
            this.cboFilterStatus = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.timerMarquee = new System.Windows.Forms.Timer(this.components);
            this.btnXemDiemCV = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCVList)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.Color.Transparent;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.ForeColor = System.Drawing.Color.White;
            this.lblSearch.Location = new System.Drawing.Point(657, 55);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(354, 29);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Tìm kiếm Tên hoặc UserID :";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(1030, 29);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(362, 55);
            this.txtSearch.TabIndex = 1;
            // 
            // dgvCVList
            // 
            this.dgvCVList.BackgroundColor = System.Drawing.Color.White;
            this.dgvCVList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCVList.Location = new System.Drawing.Point(299, 197);
            this.dgvCVList.Name = "dgvCVList";
            this.dgvCVList.RowHeadersWidth = 51;
            this.dgvCVList.RowTemplate.Height = 24;
            this.dgvCVList.Size = new System.Drawing.Size(1196, 436);
            this.dgvCVList.TabIndex = 2;
            this.dgvCVList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCVList_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(291, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(324, 48);
            this.label2.TabIndex = 8;
            this.label2.Text = "Danh sách CV :";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Gray;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(1143, 723);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(93, 52);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnPrintPreview
            // 
            this.btnPrintPreview.BackColor = System.Drawing.Color.Blue;
            this.btnPrintPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintPreview.ForeColor = System.Drawing.Color.White;
            this.btnPrintPreview.Location = new System.Drawing.Point(1352, 665);
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(143, 52);
            this.btnPrintPreview.TabIndex = 10;
            this.btnPrintPreview.Text = "In Mẫu CV";
            this.btnPrintPreview.UseVisualStyleBackColor = false;
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Blue;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(1398, 29);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(97, 58);
            this.btnSearch.TabIndex = 13;
            this.btnSearch.Text = "Tìm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefreshList
            // 
            this.btnRefreshList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnRefreshList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshList.Location = new System.Drawing.Point(298, 29);
            this.btnRefreshList.Name = "btnRefreshList";
            this.btnRefreshList.Size = new System.Drawing.Size(295, 58);
            this.btnRefreshList.TabIndex = 14;
            this.btnRefreshList.Text = "Cập nhật danh sách";
            this.btnRefreshList.UseVisualStyleBackColor = false;
            this.btnRefreshList.Click += new System.EventHandler(this.btnRefreshList_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.Red;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(1352, 723);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(143, 52);
            this.btnThoat.TabIndex = 15;
            this.btnThoat.Text = "Đăng xuất";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click_1);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.Controls.Add(this.btnXemDiemCV);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btnPendingCV);
            this.panel1.Controls.Add(this.btnRejectCV);
            this.panel1.Controls.Add(this.btnApproveCV);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.lblGreeting);
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(12, 29);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(280, 750);
            this.panel1.TabIndex = 17;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(-1, 266);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(285, 45);
            this.button3.TabIndex = 33;
            this.button3.Text = "Biểu đồ thống kê";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(-1, 217);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(285, 45);
            this.button2.TabIndex = 32;
            this.button2.Text = "Quản lý tài khoản ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(-2, 168);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(285, 45);
            this.button1.TabIndex = 31;
            this.button1.Text = "Quản lý CV";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnPendingCV
            // 
            this.btnPendingCV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnPendingCV.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPendingCV.ForeColor = System.Drawing.Color.Black;
            this.btnPendingCV.Location = new System.Drawing.Point(54, 550);
            this.btnPendingCV.Name = "btnPendingCV";
            this.btnPendingCV.Size = new System.Drawing.Size(155, 52);
            this.btnPendingCV.TabIndex = 30;
            this.btnPendingCV.Text = "Chưa chấm ";
            this.btnPendingCV.UseVisualStyleBackColor = false;
            this.btnPendingCV.Click += new System.EventHandler(this.btnPendingCV_Click);
            // 
            // btnRejectCV
            // 
            this.btnRejectCV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnRejectCV.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectCV.ForeColor = System.Drawing.Color.Black;
            this.btnRejectCV.Location = new System.Drawing.Point(54, 492);
            this.btnRejectCV.Name = "btnRejectCV";
            this.btnRejectCV.Size = new System.Drawing.Size(155, 52);
            this.btnRejectCV.TabIndex = 28;
            this.btnRejectCV.Text = "Chấm CV rớt";
            this.btnRejectCV.UseVisualStyleBackColor = false;
            this.btnRejectCV.Click += new System.EventHandler(this.btnRejectCV_Click);
            // 
            // btnApproveCV
            // 
            this.btnApproveCV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnApproveCV.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproveCV.ForeColor = System.Drawing.Color.Black;
            this.btnApproveCV.Location = new System.Drawing.Point(54, 434);
            this.btnApproveCV.Name = "btnApproveCV";
            this.btnApproveCV.Size = new System.Drawing.Size(155, 52);
            this.btnApproveCV.TabIndex = 27;
            this.btnApproveCV.Text = "Chấm CV đạt";
            this.btnApproveCV.UseVisualStyleBackColor = false;
            this.btnApproveCV.Click += new System.EventHandler(this.btnApproveCV_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.Location = new System.Drawing.Point(9, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(85, 66);
            this.pictureBox1.TabIndex = 29;
            this.pictureBox1.TabStop = false;
            // 
            // lblGreeting
            // 
            this.lblGreeting.AutoSize = true;
            this.lblGreeting.BackColor = System.Drawing.Color.White;
            this.lblGreeting.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGreeting.ForeColor = System.Drawing.Color.Black;
            this.lblGreeting.Location = new System.Drawing.Point(3, 72);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Padding = new System.Windows.Forms.Padding(0, 0, 60, 0);
            this.lblGreeting.Size = new System.Drawing.Size(321, 39);
            this.lblGreeting.TabIndex = 28;
            this.lblGreeting.Text = "Hiện username";
            this.lblGreeting.Click += new System.EventHandler(this.lblGreeting_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(1013, 723);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(124, 52);
            this.btnEdit.TabIndex = 11;
            this.btnEdit.Text = "Chỉnh Sửa";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCreateCV
            // 
            this.btnCreateCV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCreateCV.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateCV.ForeColor = System.Drawing.Color.Black;
            this.btnCreateCV.Location = new System.Drawing.Point(852, 723);
            this.btnCreateCV.Name = "btnCreateCV";
            this.btnCreateCV.Size = new System.Drawing.Size(155, 52);
            this.btnCreateCV.TabIndex = 3;
            this.btnCreateCV.Text = "Tạo CV mới";
            this.btnCreateCV.UseVisualStyleBackColor = false;
            this.btnCreateCV.Click += new System.EventHandler(this.btnCreateCV_Click);
            // 
            // clbSkills
            // 
            this.clbSkills.BackColor = System.Drawing.Color.White;
            this.clbSkills.FormattingEnabled = true;
            this.clbSkills.Location = new System.Drawing.Point(1198, 102);
            this.clbSkills.Name = "clbSkills";
            this.clbSkills.Size = new System.Drawing.Size(173, 89);
            this.clbSkills.TabIndex = 25;
            // 
            // btnFilterSkill
            // 
            this.btnFilterSkill.BackColor = System.Drawing.Color.Blue;
            this.btnFilterSkill.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilterSkill.ForeColor = System.Drawing.Color.White;
            this.btnFilterSkill.Location = new System.Drawing.Point(1377, 125);
            this.btnFilterSkill.Name = "btnFilterSkill";
            this.btnFilterSkill.Size = new System.Drawing.Size(118, 60);
            this.btnFilterSkill.TabIndex = 26;
            this.btnFilterSkill.Text = "Lọc kỹ năng";
            this.btnFilterSkill.UseVisualStyleBackColor = false;
            this.btnFilterSkill.Click += new System.EventHandler(this.btnFilterSkill_Click);
            // 
            // cboFilterStatus
            // 
            this.cboFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterStatus.FormattingEnabled = true;
            this.cboFilterStatus.Location = new System.Drawing.Point(854, 145);
            this.cboFilterStatus.Name = "cboFilterStatus";
            this.cboFilterStatus.Size = new System.Drawing.Size(170, 24);
            this.cboFilterStatus.TabIndex = 27;
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.Color.Blue;
            this.btnFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(1030, 125);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(136, 60);
            this.btnFilter.TabIndex = 29;
            this.btnFilter.Text = "Lọc trạng thái";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // timerMarquee
            // 
            this.timerMarquee.Enabled = true;
            this.timerMarquee.Tick += new System.EventHandler(this.timerMarquee_Tick);
            // 
            // btnXemDiemCV
            // 
            this.btnXemDiemCV.BackColor = System.Drawing.Color.Blue;
            this.btnXemDiemCV.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemDiemCV.ForeColor = System.Drawing.Color.Transparent;
            this.btnXemDiemCV.Location = new System.Drawing.Point(54, 376);
            this.btnXemDiemCV.Name = "btnXemDiemCV";
            this.btnXemDiemCV.Size = new System.Drawing.Size(155, 52);
            this.btnXemDiemCV.TabIndex = 34;
            this.btnXemDiemCV.Text = "Xem điểm CV";
            this.btnXemDiemCV.UseVisualStyleBackColor = false;
            this.btnXemDiemCV.Click += new System.EventHandler(this.btnXemDiemCV_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1582, 803);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.cboFilterStatus);
            this.Controls.Add(this.btnFilterSkill);
            this.Controls.Add(this.clbSkills);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnRefreshList);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnPrintPreview);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCreateCV);
            this.Controls.Add(this.dgvCVList);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCVList)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvCVList;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnPrintPreview;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefreshList;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnCreateCV;
        private System.Windows.Forms.CheckedListBox clbSkills;
        private System.Windows.Forms.Button btnFilterSkill;
        private System.Windows.Forms.Button btnApproveCV;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Button btnRejectCV;
        private System.Windows.Forms.Button btnPendingCV;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cboFilterStatus;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Timer timerMarquee;
        private System.Windows.Forms.Button btnXemDiemCV;
    }
}