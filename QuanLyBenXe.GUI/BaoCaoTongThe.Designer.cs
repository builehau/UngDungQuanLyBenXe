namespace QuanLyBenXe.GUI
{
    partial class BaoCaoTongThe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BaoCaoTongThe));
            this.crystalReportViewerTK = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crystalReportViewerTK
            // 
            this.crystalReportViewerTK.ActiveViewIndex = -1;
            this.crystalReportViewerTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewerTK.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewerTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewerTK.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewerTK.Name = "crystalReportViewerTK";
            this.crystalReportViewerTK.ShowCloseButton = false;
            this.crystalReportViewerTK.ShowLogo = false;
            this.crystalReportViewerTK.Size = new System.Drawing.Size(800, 450);
            this.crystalReportViewerTK.TabIndex = 0;
            this.crystalReportViewerTK.Load += new System.EventHandler(this.crystalReportViewer1_Load);
            // 
            // BaoCaoTongThe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crystalReportViewerTK);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "BaoCaoTongThe";
            this.Text = "BaoCaoTongThe";
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewerTK;
    }
}