namespace Tyuiu.SerkovEA.Sprint7.Project.V0
{
    partial class FormManual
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
            this.textBoxManual_SEA = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBoxManual_SEA
            // 
            this.textBoxManual_SEA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxManual_SEA.Location = new System.Drawing.Point(0, 0);
            this.textBoxManual_SEA.Multiline = true;
            this.textBoxManual_SEA.Name = "textBoxManual_SEA";
            this.textBoxManual_SEA.ReadOnly = true;
            this.textBoxManual_SEA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxManual_SEA.Size = new System.Drawing.Size(484, 361);
            this.textBoxManual_SEA.TabIndex = 0;
            this.textBoxManual_SEA.Text = "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\r\n\r\n1. Запустите приложение.\r\n2. Нажмите кнопку \"Открыть\" на верхней панели, чтобы загрузить CSV файл с данными.\r\n3. В левой панели можно добавлять, редактировать и удалять записи.\r\n4. Для поиска введите тему в поле \"Введите тему для поиска\" и нажмите \"Найти\".\r\n5. В нижней левой части отображается статистика по текущим данным.\r\n6. Справа вверху отображается таблица, а снизу - гистограмма стоимостей видеоклипов.\r\n7. Для сохранения изменений нажмите \"Сохранить\".";
            // 
            // FormManual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 361);
            this.Controls.Add(this.textBoxManual_SEA);
            this.Name = "FormManual";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Руководство пользователя";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBoxManual_SEA;
    }
}