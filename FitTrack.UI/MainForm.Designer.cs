namespace FitTrack.UI
{
    partial class MainForm
    {
        
        private System.ComponentModel.IContainer components = null;

       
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvMembers = new DataGridView();
            btnAddMember = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            label1 = new Label();
            lblTotalCount = new Label();
            lblActiveTitle = new Label();
            lblActiveCount = new Label();
            lblRecentTitle = new Label();
            lblRecentMember = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvMembers
            // 
            dgvMembers.AccessibleRole = AccessibleRole.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.SteelBlue;
            dgvMembers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.BackgroundColor = Color.WhiteSmoke;
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(-10, 128);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.RowTemplate.Height = 25;
            dgvMembers.Size = new Size(807, 187);
            dgvMembers.TabIndex = 0;
            dgvMembers.CellContentClick += dgvMembers_CellContentClick;
            // 
            // btnAddMember
            // 
            btnAddMember.Location = new Point(306, 83);
            btnAddMember.Name = "btnAddMember";
            btnAddMember.Size = new Size(150, 23);
            btnAddMember.TabIndex = 1;
            btnAddMember.Text = "Add New Member";
            btnAddMember.UseVisualStyleBackColor = true;
            btnAddMember.Click += btnAddMember_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(lblTotalCount);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(124, 49);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SeaGreen;
            panel2.Controls.Add(lblActiveCount);
            panel2.Controls.Add(lblActiveTitle);
            panel2.Location = new Point(317, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(124, 49);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // panel3
            // 
            panel3.BackColor = Color.OrangeRed;
            panel3.Controls.Add(lblRecentMember);
            panel3.Controls.Add(lblRecentTitle);
            panel3.Location = new Point(670, 1);
            panel3.Name = "panel3";
            panel3.Size = new Size(124, 49);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 4;
            label1.Text = "TOTAL MEMBERS";
            label1.Click += label1_Click;
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Location = new Point(3, 22);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(13, 15);
            lblTotalCount.TabIndex = 5;
            lblTotalCount.Text = "0";
            // 
            // lblActiveTitle
            // 
            lblActiveTitle.AutoSize = true;
            lblActiveTitle.Location = new Point(3, 0);
            lblActiveTitle.Name = "lblActiveTitle";
            lblActiveTitle.Size = new Size(104, 15);
            lblActiveTitle.TabIndex = 6;
            lblActiveTitle.Text = "YEARLY MEMBERS";
            // 
            // lblActiveCount
            // 
            lblActiveCount.AutoSize = true;
            lblActiveCount.Location = new Point(3, 22);
            lblActiveCount.Name = "lblActiveCount";
            lblActiveCount.Size = new Size(13, 15);
            lblActiveCount.TabIndex = 7;
            lblActiveCount.Text = "0";
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Location = new Point(3, 0);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(74, 15);
            lblRecentTitle.TabIndex = 8;
            lblRecentTitle.Text = "LAST ADDED";
            // 
            // lblRecentMember
            // 
            lblRecentMember.AutoSize = true;
            lblRecentMember.Location = new Point(3, 22);
            lblRecentMember.Name = "lblRecentMember";
            lblRecentMember.Size = new Size(12, 15);
            lblRecentMember.TabIndex = 9;
            lblRecentMember.Text = "-";
            lblRecentMember.Click += label6_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnAddMember);
            Controls.Add(dgvMembers);
            Name = "MainForm";
            Text = "FitTrack - Main Dashboard";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMembers;
        private Button btnAddMember;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label lblTotalCount;
        private Label label1;
        private Label lblActiveCount;
        private Label lblActiveTitle;
        private Label lblRecentMember;
        private Label lblRecentTitle;
    }
}
