namespace Очень_надо
{
    partial class FormBedOverview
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBedOverview));
            this.txtSearchCustom = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtSearchCustom
            // 
            this.txtSearchCustom.Location = new System.Drawing.Point(979, 166);
            this.txtSearchCustom.Name = "txtSearchCustom";
            this.txtSearchCustom.Size = new System.Drawing.Size(100, 29);
            this.txtSearchCustom.TabIndex = 3;
            // 
            // FormBedOverview
            // 
            this.ClientSize = new System.Drawing.Size(1385, 641);
            this.Controls.Add(this.txtSearchCustom);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormBedOverview";
            this.Text = "Cura Dubia Protocolum";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlDepartments;
        private System.Windows.Forms.TextBox txtSearchCustom;
    }
}