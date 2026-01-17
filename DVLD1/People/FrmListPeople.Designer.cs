namespace WindowsFormsApp1.People
{
    partial class FrmListPeople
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
            this.dgvListPeople = new System.Windows.Forms.DataGridView();
            this.lblTitile = new System.Windows.Forms.Label();
            this.CmsPeople = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AddPerson = new System.Windows.Forms.ToolStripMenuItem();
            this.updatePerson = new System.Windows.Forms.ToolStripMenuItem();
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.showPersonInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListPeople)).BeginInit();
            this.CmsPeople.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvListPeople
            // 
            this.dgvListPeople.AllowUserToAddRows = false;
            this.dgvListPeople.AllowUserToDeleteRows = false;
            this.dgvListPeople.AllowUserToOrderColumns = true;
            this.dgvListPeople.BackgroundColor = System.Drawing.Color.Aqua;
            this.dgvListPeople.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListPeople.ContextMenuStrip = this.CmsPeople;
            this.dgvListPeople.Cursor = System.Windows.Forms.Cursors.Default;
            this.dgvListPeople.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvListPeople.GridColor = System.Drawing.SystemColors.ControlText;
            this.dgvListPeople.Location = new System.Drawing.Point(0, 99);
            this.dgvListPeople.Name = "dgvListPeople";
            this.dgvListPeople.ReadOnly = true;
            this.dgvListPeople.Size = new System.Drawing.Size(1080, 447);
            this.dgvListPeople.TabIndex = 1;
            // 
            // lblTitile
            // 
            this.lblTitile.AutoSize = true;
            this.lblTitile.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitile.Location = new System.Drawing.Point(444, 9);
            this.lblTitile.Name = "lblTitile";
            this.lblTitile.Size = new System.Drawing.Size(190, 29);
            this.lblTitile.TabIndex = 2;
            this.lblTitile.Text = "Manage People ";
            // 
            // CmsPeople
            // 
            this.CmsPeople.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddPerson,
            this.updatePerson,
            this.Delete,
            this.showPersonInfoToolStripMenuItem});
            this.CmsPeople.Name = "CmsPeople";
            this.CmsPeople.Size = new System.Drawing.Size(167, 92);
            // 
            // AddPerson
            // 
            this.AddPerson.Name = "AddPerson";
            this.AddPerson.Size = new System.Drawing.Size(180, 22);
            this.AddPerson.Text = "Add Person";
            this.AddPerson.Click += new System.EventHandler(this.AddPerson_Click);
            // 
            // updatePerson
            // 
            this.updatePerson.Name = "updatePerson";
            this.updatePerson.Size = new System.Drawing.Size(180, 22);
            this.updatePerson.Text = "Update Person";
            this.updatePerson.Click += new System.EventHandler(this.updatePerson_Click);
            // 
            // Delete
            // 
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(180, 22);
            this.Delete.Text = "Delete";
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // showPersonInfoToolStripMenuItem
            // 
            this.showPersonInfoToolStripMenuItem.Name = "showPersonInfoToolStripMenuItem";
            this.showPersonInfoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.showPersonInfoToolStripMenuItem.Text = "Show Person Info";
            this.showPersonInfoToolStripMenuItem.Click += new System.EventHandler(this.showPersonInfoToolStripMenuItem_Click);
            // 
            // FrmListPeople
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 546);
            this.Controls.Add(this.lblTitile);
            this.Controls.Add(this.dgvListPeople);
            this.Name = "FrmListPeople";
            this.Text = "FrmListPeople";
            this.Load += new System.EventHandler(this.FrmListPeople_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListPeople)).EndInit();
            this.CmsPeople.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListPeople;
        private System.Windows.Forms.Label lblTitile;
        private System.Windows.Forms.ContextMenuStrip CmsPeople;
        private System.Windows.Forms.ToolStripMenuItem AddPerson;
        private System.Windows.Forms.ToolStripMenuItem updatePerson;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private System.Windows.Forms.ToolStripMenuItem showPersonInfoToolStripMenuItem;
    }
}