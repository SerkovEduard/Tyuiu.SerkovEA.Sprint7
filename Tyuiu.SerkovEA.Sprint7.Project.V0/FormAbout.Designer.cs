namespace Tyuiu.SerkovEA.Sprint7.Project.V0
{
    partial class FormAbout
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxInfo_SEA = new System.Windows.Forms.TextBox();
            this.buttonClose_SEA = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxInfo_SEA
            // 
            this.textBoxInfo_SEA.Location = new System.Drawing.Point(12, 12);
            this.textBoxInfo_SEA.Multiline = true;
            this.textBoxInfo_SEA.Name = "textBoxInfo_SEA";
            this.textBoxInfo_SEA.ReadOnly = true;
            this.textBoxInfo_SEA.Size = new System.Drawing.Size(360, 200);
            this.textBoxInfo_SEA.TabIndex = 0;
            this.textBoxInfo_SEA.Text = "Разработчик: Серков Е.А.\r\nГруппа: НТм-25-1\r\n\r\nПрограмма разработана в рамках изучения языка C#\r\n\r\nТема: Создание Windows-приложений\r\nЗадание: Sprint 7, Project.V0\r\nПредметная область: Каталог видеоклипов";
            // 
            // buttonClose_SEA
            // 
            this.buttonClose_SEA.Location = new System.Drawing.Point(297, 220);
            this.buttonClose_SEA.Name = "buttonClose_SEA";
            this.buttonClose_SEA.Size = new System.Drawing.Size(75, 23);
            this.buttonClose_SEA.TabIndex = 1;
            this.buttonClose_SEA.Text = "Ок";
            this.buttonClose_SEA.UseVisualStyleBackColor = true;
            this.buttonClose_SEA.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // FormAbout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 255);
            this.Controls.Add(this.buttonClose_SEA);
            this.Controls.Add(this.textBoxInfo_SEA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAbout";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "О программе";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBoxInfo_SEA;
        private System.Windows.Forms.Button buttonClose_SEA;
    }
}