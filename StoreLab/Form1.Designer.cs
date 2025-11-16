namespace StoreLab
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tbDBName = new System.Windows.Forms.TextBox();
            this.btnInit = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.tbSQLQuery = new System.Windows.Forms.TextBox();
            this.btnQueryToClipboard = new System.Windows.Forms.Button();
            this.btnDropTable = new System.Windows.Forms.Button();
            this.pbTest = new System.Windows.Forms.PictureBox();
            this.btnAddControl = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lbHint1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbTest)).BeginInit();
            this.SuspendLayout();
            // 
            // tbDBName
            // 
            this.tbDBName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbDBName.Location = new System.Drawing.Point(52, 82);
            this.tbDBName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbDBName.Name = "tbDBName";
            this.tbDBName.Size = new System.Drawing.Size(168, 38);
            this.tbDBName.TabIndex = 0;
            this.tbDBName.Text = "Test.db";
            // 
            // btnInit
            // 
            this.btnInit.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnInit.Location = new System.Drawing.Point(52, 25);
            this.btnInit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInit.Name = "btnInit";
            this.btnInit.Size = new System.Drawing.Size(136, 37);
            this.btnInit.TabIndex = 1;
            this.btnInit.Text = "Создать";
            this.btnInit.UseVisualStyleBackColor = true;
            this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox2.Location = new System.Drawing.Point(680, 78);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(168, 38);
            this.textBox2.TabIndex = 0;
            // 
            // tbSQLQuery
            // 
            this.tbSQLQuery.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbSQLQuery.Location = new System.Drawing.Point(23, 217);
            this.tbSQLQuery.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbSQLQuery.Multiline = true;
            this.tbSQLQuery.Name = "tbSQLQuery";
            this.tbSQLQuery.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbSQLQuery.Size = new System.Drawing.Size(540, 131);
            this.tbSQLQuery.TabIndex = 2;
            // 
            // btnQueryToClipboard
            // 
            this.btnQueryToClipboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnQueryToClipboard.Location = new System.Drawing.Point(574, 217);
            this.btnQueryToClipboard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnQueryToClipboard.Name = "btnQueryToClipboard";
            this.btnQueryToClipboard.Size = new System.Drawing.Size(92, 130);
            this.btnQueryToClipboard.TabIndex = 3;
            this.btnQueryToClipboard.Text = "В буфер";
            this.btnQueryToClipboard.UseVisualStyleBackColor = true;
            this.btnQueryToClipboard.Click += new System.EventHandler(this.btnQueryToClipboard_Click);
            // 
            // btnDropTable
            // 
            this.btnDropTable.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDropTable.Location = new System.Drawing.Point(983, 78);
            this.btnDropTable.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDropTable.Name = "btnDropTable";
            this.btnDropTable.Size = new System.Drawing.Size(231, 37);
            this.btnDropTable.TabIndex = 1;
            this.btnDropTable.Text = "Удалить таблицу";
            this.btnDropTable.UseVisualStyleBackColor = true;
            this.btnDropTable.Click += new System.EventHandler(this.btnDropTable_Click);
            // 
            // pbTest
            // 
            this.pbTest.Image = ((System.Drawing.Image)(resources.GetObject("pbTest.Image")));
            this.pbTest.Location = new System.Drawing.Point(971, 147);
            this.pbTest.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pbTest.Name = "pbTest";
            this.pbTest.Size = new System.Drawing.Size(82, 56);
            this.pbTest.TabIndex = 4;
            this.pbTest.TabStop = false;
            // 
            // btnAddControl
            // 
            this.btnAddControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddControl.Location = new System.Drawing.Point(865, 82);
            this.btnAddControl.Name = "btnAddControl";
            this.btnAddControl.Size = new System.Drawing.Size(75, 35);
            this.btnAddControl.TabIndex = 5;
            this.btnAddControl.Text = "+";
            this.btnAddControl.UseVisualStyleBackColor = true;
            this.btnAddControl.Click += new System.EventHandler(this.btnAddControl_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1088, 187);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 6;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // lbHint1
            // 
            this.lbHint1.AutoSize = true;
            this.lbHint1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbHint1.Location = new System.Drawing.Point(503, 82);
            this.lbHint1.Name = "lbHint1";
            this.lbHint1.Size = new System.Drawing.Size(172, 26);
            this.lbHint1.TabIndex = 7;
            this.lbHint1.Text = "Добавить текст";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1257, 366);
            this.Controls.Add(this.lbHint1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnAddControl);
            this.Controls.Add(this.pbTest);
            this.Controls.Add(this.btnQueryToClipboard);
            this.Controls.Add(this.tbSQLQuery);
            this.Controls.Add(this.btnDropTable);
            this.Controls.Add(this.btnInit);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.tbDBName);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbTest)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbDBName;
        private System.Windows.Forms.Button btnInit;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox tbSQLQuery;
        private System.Windows.Forms.Button btnQueryToClipboard;
        private System.Windows.Forms.Button btnDropTable;
        private System.Windows.Forms.PictureBox pbTest;
        private System.Windows.Forms.Button btnAddControl;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lbHint1;
    }
}

