namespace mainbook
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnShowBook = new System.Windows.Forms.Button();
            this.listBoxBook = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnShowBook
            // 
            this.btnShowBook.Location = new System.Drawing.Point(215, 12);
            this.btnShowBook.Name = "btnShowBook";
            this.btnShowBook.Size = new System.Drawing.Size(156, 49);
            this.btnShowBook.TabIndex = 0;
            this.btnShowBook.Text = "Показать книгу";
            this.btnShowBook.UseVisualStyleBackColor = true;
            this.btnShowBook.Click += new System.EventHandler(this.btnShowBook_Click);
            // 
            // listBoxBook
            // 
            this.listBoxBook.FormattingEnabled = true;
            this.listBoxBook.ItemHeight = 16;
            this.listBoxBook.Location = new System.Drawing.Point(12, 67);
            this.listBoxBook.Name = "listBoxBook";
            this.listBoxBook.Size = new System.Drawing.Size(535, 244);
            this.listBoxBook.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(559, 320);
            this.Controls.Add(this.listBoxBook);
            this.Controls.Add(this.btnShowBook);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnShowBook;
        private System.Windows.Forms.ListBox listBoxBook;
    }
}

