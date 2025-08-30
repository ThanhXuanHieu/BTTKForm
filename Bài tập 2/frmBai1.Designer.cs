namespace Bài_tập_2
{
    partial class frmBai1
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
            this.lbThietBi = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lbThietBi
            // 
            this.lbThietBi.FormattingEnabled = true;
            this.lbThietBi.ItemHeight = 16;
            this.lbThietBi.Location = new System.Drawing.Point(12, 12);
            this.lbThietBi.Name = "lbThietBi";
            this.lbThietBi.Size = new System.Drawing.Size(313, 292);
            this.lbThietBi.TabIndex = 0;
            // 
            // frmBai1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(337, 314);
            this.Controls.Add(this.lbThietBi);
            this.Name = "frmBai1";
            this.Text = "Thiết bị";
            this.Load += new System.EventHandler(this.frmBai1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lbThietBi;
    }
}