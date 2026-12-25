
namespace Shixiyeva_Firuze_Bonus_Hefte12
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStudents;
        private System.Windows.Forms.Label lblErrors;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.ListBox lstErrors;
        private System.Windows.Forms.Label lblStudentCount;
        private System.Windows.Forms.Label lblErrorCount;
        private System.Windows.Forms.Label lblFooter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStudents = new System.Windows.Forms.Label();
            this.lblErrors = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.lstErrors = new System.Windows.Forms.ListBox();
            this.lblStudentCount = new System.Windows.Forms.Label();
            this.lblErrorCount = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // FORM
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 243, 250);
            this.ClientSize = new System.Drawing.Size(1050, 720);
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tələbə Siyahısı İdxalçısı";
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            // HEADER
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(91, 63, 153);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1050, 125);

            // TITLE
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(35, 22);
            this.lblTitle.Text = "Tələbə Siyahısı İdxalçısı";

            // SUBTITLE
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font(
                "Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(225, 215, 245);
            this.lblSubtitle.Location = new System.Drawing.Point(40, 78);
            this.lblSubtitle.Text = "JSON faylından tələbələrin məlumatlarının yüklənməsi və yoxlanılması";

            // MAIN PANEL
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(245, 243, 250);
            this.pnlMain.Controls.Add(this.btnLoad);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.lblStudents);
            this.pnlMain.Controls.Add(this.lblErrors);
            this.pnlMain.Controls.Add(this.dgvStudents);
            this.pnlMain.Controls.Add(this.lstErrors);
            this.pnlMain.Controls.Add(this.lblStudentCount);
            this.pnlMain.Controls.Add(this.lblErrorCount);
            this.pnlMain.Controls.Add(this.lblFooter);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Padding = new System.Windows.Forms.Padding(30);

            // LOAD BUTTON
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(112, 79, 180);
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLoad.Location = new System.Drawing.Point(40, 25);
            this.btnLoad.Size = new System.Drawing.Size(190, 48);
            this.btnLoad.Text = "Faylı yüklə";
            this.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // STATUS
            this.lblStatus.AutoSize = false;
            this.lblStatus.BackColor = System.Drawing.Color.White;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(91, 63, 153);
            this.lblStatus.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(250, 30);
            this.lblStatus.Size = new System.Drawing.Size(700, 38);
            this.lblStatus.Text = "Hazırdır. JSON faylını yükləyə bilərsiniz.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblStatus.Name = "lblStatus";

            // STUDENTS TITLE
            this.lblStudents.AutoSize = true;
            this.lblStudents.Font = new System.Drawing.Font(
                "Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblStudents.ForeColor = System.Drawing.Color.FromArgb(65, 49, 105);
            this.lblStudents.Location = new System.Drawing.Point(40, 100);
            this.lblStudents.Text = "Düzgün tələbələr";

            // STUDENT COUNT
            this.lblStudentCount.AutoSize = true;
            this.lblStudentCount.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStudentCount.ForeColor = System.Drawing.Color.FromArgb(36, 130, 83);
            this.lblStudentCount.Location = new System.Drawing.Point(810, 107);
            this.lblStudentCount.Text = "0 tələbə";

            // DATAGRIDVIEW
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStudents.CellBorderStyle =
                System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStudents.ColumnHeadersBorderStyle =
                System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvStudents.ColumnHeadersHeight = 42;
            this.dgvStudents.EnableHeadersVisualStyles = false;
            this.dgvStudents.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(91, 63, 153);
            this.dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;
            this.dgvStudents.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvStudents.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvStudents.DefaultCellStyle.ForeColor =
                System.Drawing.Color.FromArgb(55, 55, 65);
            this.dgvStudents.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(226, 216, 246);
            this.dgvStudents.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.FromArgb(55, 45, 80);
            this.dgvStudents.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.dgvStudents.RowTemplate.Height = 38;
            this.dgvStudents.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Location = new System.Drawing.Point(40, 135);
            this.dgvStudents.Size = new System.Drawing.Size(920, 210);
            this.dgvStudents.Name = "dgvStudents";

            // ERRORS TITLE
            this.lblErrors.AutoSize = true;
            this.lblErrors.Font = new System.Drawing.Font(
                "Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblErrors.ForeColor = System.Drawing.Color.FromArgb(180, 65, 75);
            this.lblErrors.Location = new System.Drawing.Point(40, 365);
            this.lblErrors.Text = "Xətalı elementlər";

            // ERROR COUNT
            this.lblErrorCount.AutoSize = true;
            this.lblErrorCount.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblErrorCount.ForeColor = System.Drawing.Color.FromArgb(180, 65, 75);
            this.lblErrorCount.Location = new System.Drawing.Point(810, 372);
            this.lblErrorCount.Text = "0 xəta";

            // LISTBOX
            this.lstErrors.BackColor = System.Drawing.Color.White;
            this.lstErrors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstErrors.ForeColor = System.Drawing.Color.FromArgb(160, 55, 65);
            this.lstErrors.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstErrors.HorizontalScrollbar = true;
            this.lstErrors.ItemHeight = 23;
            this.lstErrors.Location = new System.Drawing.Point(40, 400);
            this.lstErrors.Size = new System.Drawing.Size(920, 155);
            this.lstErrors.Name = "lstErrors";

            // FOOTER
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font(
                "Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.Gray;
            this.lblFooter.Location = new System.Drawing.Point(40, 580);
            this.lblFooter.Text = "Bonus tapşırıq | JSON | Exception Handling | C# Windows Forms";

            // ADD CONTROLS
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
