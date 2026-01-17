namespace WindowsFormsApp1.People
{
    partial class FrmShowPersonInfo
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
            this.usShowPersonInfo1 = new WindowsFormsApp1.People.Controls.UsShowPersonInfo();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // usShowPersonInfo1
            // 
            this.usShowPersonInfo1.Location = new System.Drawing.Point(12, 94);
            this.usShowPersonInfo1.Name = "usShowPersonInfo1";
            this.usShowPersonInfo1.Size = new System.Drawing.Size(815, 307);
            this.usShowPersonInfo1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.GreenYellow;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(340, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "PersonInfo";
            // 
            // FrmShowPersonInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 398);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.usShowPersonInfo1);
            this.Name = "FrmShowPersonInfo";
            this.Text = "FrmShowPersonInfo";
            this.Load += new System.EventHandler(this.FrmShowPersonInfo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.UsShowPersonInfo usShowPersonInfo1;
        private System.Windows.Forms.Label label1;
    }
}