namespace QuanLyBenXe.GUI
{
    partial class BaoCaoNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BaoCaoNhanVien));
            this.crystalReportViewerNV = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crystalReportViewerNV
            // 
            this.crystalReportViewerNV.ActiveViewIndex = -1;
            this.crystalReportViewerNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewerNV.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewerNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewerNV.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewerNV.Name = "crystalReportViewerNV";
            this.crystalReportViewerNV.ShowCloseButton = false;
            this.crystalReportViewerNV.ShowLogo = false;
            this.crystalReportViewerNV.Size = new System.Drawing.Size(800, 450);
            this.crystalReportViewerNV.TabIndex = 0;
            this.crystalReportViewerNV.Load += new System.EventHandler(this.crystalReportViewer1_Load);
            // 
            // BaoCaoNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crystalReportViewerNV);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "BaoCaoNhanVien";
            this.Text = "BaoCaoNhanVien";
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewerNV;
    }
}