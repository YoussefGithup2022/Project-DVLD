namespace DVLD.LocalDrivingLicenseApplication
{
    partial class FrmShowLocalDrivingLicenseAppInfo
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
            this.usLocalDrivingLicenseApp1 = new DVLD.LocalDrivingLicenseApplication.Controls.UsLocalDrivingLicenseApp();
            this.SuspendLayout();
            // 
            // usLocalDrivingLicenseApp1
            // 
            this.usLocalDrivingLicenseApp1.Location = new System.Drawing.Point(12, 12);
            this.usLocalDrivingLicenseApp1.Name = "usLocalDrivingLicenseApp1";
            this.usLocalDrivingLicenseApp1.Size = new System.Drawing.Size(949, 385);
            this.usLocalDrivingLicenseApp1.TabIndex = 0;
            // 
            // FrmShowLocalDrivingLicenseAppInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(965, 393);
            this.Controls.Add(this.usLocalDrivingLicenseApp1);
            this.Name = "FrmShowLocalDrivingLicenseAppInfo";
            this.Text = "FrmShowLocalDrivingLicenseAppInfo";
            this.Load += new System.EventHandler(this.FrmShowLocalDrivingLicenseAppInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.UsLocalDrivingLicenseApp usLocalDrivingLicenseApp1;
    }
}