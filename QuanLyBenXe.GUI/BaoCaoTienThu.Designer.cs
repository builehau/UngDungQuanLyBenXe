namespace QuanLyBenXe.GUI
{
    partial class BaoCaoTienThu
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
            this.crystalReportViewerTien = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crystalReportViewerTien
            // 
            this.crystalReportViewerTien.ActiveViewIndex = -1;
            this.crystalReportViewerTien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewerTien.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewerTien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewerTien.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewerTien.Name = "crystalReportViewerTien";
            this.crystalReportViewerTien.ShowCloseButton = false;
            this.crystalReportViewerTien.ShowLogo = false;
            this.crystalReportViewerTien.Size = new System.Drawing.Size(800, 450);
            this.crystalReportViewerTien.TabIndex = 0;
            this.crystalReportViewerTien.Load += new System.EventHandler(this.crystalReportViewerTien_Load);
            // 
            // BaoCaoTienThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crystalReportViewerTien);
            this.Name = "BaoCaoTienThu";
            this.Text = "BaoCaoTienThu";
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewerTien;
    }
}