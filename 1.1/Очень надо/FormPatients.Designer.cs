namespace Очень_надо
{
    partial class FormPatients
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPatients));
            this.btnMarkBroken = new System.Windows.Forms.Button();
            this.btnDischarge = new System.Windows.Forms.Button();
            this.btnRepairBed = new System.Windows.Forms.Button();
            this.tabControlDepartments = new System.Windows.Forms.TabControl();
            this.button1 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMarkBroken
            // 
            this.btnMarkBroken.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnMarkBroken.Location = new System.Drawing.Point(246, 526);
            this.btnMarkBroken.Name = "btnMarkBroken";
            this.btnMarkBroken.Size = new System.Drawing.Size(181, 33);
            this.btnMarkBroken.TabIndex = 9;
            this.btnMarkBroken.Text = "Поврежденная койка";
            this.btnMarkBroken.UseVisualStyleBackColor = false;
            // 
            // btnDischarge
            // 
            this.btnDischarge.Location = new System.Drawing.Point(832, 526);
            this.btnDischarge.Name = "btnDischarge";
            this.btnDischarge.Size = new System.Drawing.Size(177, 33);
            this.btnDischarge.TabIndex = 10;
            this.btnDischarge.Text = "Распечатать документы";
            this.btnDischarge.UseVisualStyleBackColor = true;
            // 
            // btnRepairBed
            // 
            this.btnRepairBed.Location = new System.Drawing.Point(64, 526);
            this.btnRepairBed.Name = "btnRepairBed";
            this.btnRepairBed.Size = new System.Drawing.Size(168, 33);
            this.btnRepairBed.TabIndex = 11;
            this.btnRepairBed.Text = "Койка после ремонта";
            this.btnRepairBed.UseVisualStyleBackColor = true;
            // 
            // tabControlDepartments
            // 
            this.tabControlDepartments.Location = new System.Drawing.Point(146, 127);
            this.tabControlDepartments.Name = "tabControlDepartments";
            this.tabControlDepartments.SelectedIndex = 0;
            this.tabControlDepartments.Size = new System.Drawing.Size(850, 393);
            this.tabControlDepartments.TabIndex = 12;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(433, 526);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(208, 33);
            this.button1.TabIndex = 13;
            this.button1.Text = "Изменить данные пациента";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(27, 116);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(74, 37);
            this.btnClose.TabIndex = 78;
            this.btnClose.Text = "Назад";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(647, 526);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(177, 33);
            this.button2.TabIndex = 79;
            this.button2.Text = "Выписать пациента";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FormPatients
            // 
            this.ClientSize = new System.Drawing.Size(1169, 617);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tabControlDepartments);
            this.Controls.Add(this.btnRepairBed);
            this.Controls.Add(this.btnDischarge);
            this.Controls.Add(this.btnMarkBroken);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormPatients";
            this.Text = "Cura Dubia Protocolum";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMarkBroken;
        private System.Windows.Forms.Button btnDischarge;
        private System.Windows.Forms.Button btnRepairBed;
        private System.Windows.Forms.TabControl tabControlDepartments;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button button2;
    }
}