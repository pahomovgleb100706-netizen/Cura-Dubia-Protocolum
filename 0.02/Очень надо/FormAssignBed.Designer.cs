using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Очень_надо
{
    partial class FormAssignBed
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControlDepartments;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }
      
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAssignBed));
            this.tabControlDepartments = new System.Windows.Forms.TabControl();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tabControlDepartments
            // 
            this.tabControlDepartments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlDepartments.Location = new System.Drawing.Point(25, 115);
            this.tabControlDepartments.Name = "tabControlDepartments";
            this.tabControlDepartments.SelectedIndex = 0;
            this.tabControlDepartments.Size = new System.Drawing.Size(1001, 524);
            this.tabControlDepartments.TabIndex = 0;
            this.tabControlDepartments.SelectedIndexChanged += new System.EventHandler(this.tabControlDepartments_SelectedIndexChanged);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(25, 25);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "← Назад";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // FormAssignBed
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 701);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabControlDepartments);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FormAssignBed";
            this.Text = "Cura Dubia — Назначение койки";
            this.ResumeLayout(false);

        }
    }
}