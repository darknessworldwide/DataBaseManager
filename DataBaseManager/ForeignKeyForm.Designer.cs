namespace DatabaseManager
{
    partial class ForeignKeyForm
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
            this.comboBoxParentTable = new System.Windows.Forms.ComboBox();
            this.comboBoxChildTable = new System.Windows.Forms.ComboBox();
            this.comboBoxParentColumn = new System.Windows.Forms.ComboBox();
            this.comboBoxChildColumn = new System.Windows.Forms.ComboBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.labelParentTable = new System.Windows.Forms.Label();
            this.labelChildTable = new System.Windows.Forms.Label();
            this.labelParentColumn = new System.Windows.Forms.Label();
            this.labelChildColumn = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // comboBoxParentTable
            // 
            this.comboBoxParentTable.FormattingEnabled = true;
            this.comboBoxParentTable.Location = new System.Drawing.Point(12, 25);
            this.comboBoxParentTable.Name = "comboBoxParentTable";
            this.comboBoxParentTable.Size = new System.Drawing.Size(200, 21);
            this.comboBoxParentTable.TabIndex = 0;
            this.comboBoxParentTable.SelectedIndexChanged += new System.EventHandler(this.comboBoxParentTable_SelectedIndexChanged);
            // 
            // comboBoxChildTable
            // 
            this.comboBoxChildTable.FormattingEnabled = true;
            this.comboBoxChildTable.Location = new System.Drawing.Point(228, 25);
            this.comboBoxChildTable.Name = "comboBoxChildTable";
            this.comboBoxChildTable.Size = new System.Drawing.Size(200, 21);
            this.comboBoxChildTable.TabIndex = 1;
            this.comboBoxChildTable.SelectedIndexChanged += new System.EventHandler(this.comboBoxChildTable_SelectedIndexChanged);
            // 
            // comboBoxParentColumn
            // 
            this.comboBoxParentColumn.FormattingEnabled = true;
            this.comboBoxParentColumn.Location = new System.Drawing.Point(12, 70);
            this.comboBoxParentColumn.Name = "comboBoxParentColumn";
            this.comboBoxParentColumn.Size = new System.Drawing.Size(200, 21);
            this.comboBoxParentColumn.TabIndex = 2;
            // 
            // comboBoxChildColumn
            // 
            this.comboBoxChildColumn.FormattingEnabled = true;
            this.comboBoxChildColumn.Location = new System.Drawing.Point(228, 70);
            this.comboBoxChildColumn.Name = "comboBoxChildColumn";
            this.comboBoxChildColumn.Size = new System.Drawing.Size(200, 21);
            this.comboBoxChildColumn.TabIndex = 3;
            // 
            // buttonOK
            // 
            this.buttonOK.AutoSize = true;
            this.buttonOK.Location = new System.Drawing.Point(272, 111);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 7;
            this.buttonOK.Text = "ОК";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.AutoSize = true;
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(353, 111);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 8;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // labelParentTable
            // 
            this.labelParentTable.AutoSize = true;
            this.labelParentTable.Location = new System.Drawing.Point(9, 9);
            this.labelParentTable.Name = "labelParentTable";
            this.labelParentTable.Size = new System.Drawing.Size(123, 13);
            this.labelParentTable.TabIndex = 9;
            this.labelParentTable.Text = "Родительская таблица";
            // 
            // labelChildTable
            // 
            this.labelChildTable.AutoSize = true;
            this.labelChildTable.Location = new System.Drawing.Point(225, 9);
            this.labelChildTable.Name = "labelChildTable";
            this.labelChildTable.Size = new System.Drawing.Size(101, 13);
            this.labelChildTable.TabIndex = 10;
            this.labelChildTable.Text = "Дочерняя таблица";
            // 
            // labelParentColumn
            // 
            this.labelParentColumn.AutoSize = true;
            this.labelParentColumn.Location = new System.Drawing.Point(9, 54);
            this.labelParentColumn.Name = "labelParentColumn";
            this.labelParentColumn.Size = new System.Drawing.Size(123, 13);
            this.labelParentColumn.TabIndex = 11;
            this.labelParentColumn.Text = "Родительский столбец";
            // 
            // labelChildColumn
            // 
            this.labelChildColumn.AutoSize = true;
            this.labelChildColumn.Location = new System.Drawing.Point(225, 54);
            this.labelChildColumn.Name = "labelChildColumn";
            this.labelChildColumn.Size = new System.Drawing.Size(101, 13);
            this.labelChildColumn.TabIndex = 12;
            this.labelChildColumn.Text = "Дочерний столбец";
            // 
            // ForeignKeyForm
            // 
            this.AcceptButton = this.buttonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(440, 146);
            this.Controls.Add(this.labelChildColumn);
            this.Controls.Add(this.labelParentColumn);
            this.Controls.Add(this.labelChildTable);
            this.Controls.Add(this.labelParentTable);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.comboBoxChildColumn);
            this.Controls.Add(this.comboBoxParentColumn);
            this.Controls.Add(this.comboBoxChildTable);
            this.Controls.Add(this.comboBoxParentTable);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ForeignKeyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Создание внешнего ключа";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxParentTable;
        private System.Windows.Forms.ComboBox comboBoxChildTable;
        private System.Windows.Forms.ComboBox comboBoxParentColumn;
        private System.Windows.Forms.ComboBox comboBoxChildColumn;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label labelParentTable;
        private System.Windows.Forms.Label labelChildTable;
        private System.Windows.Forms.Label labelParentColumn;
        private System.Windows.Forms.Label labelChildColumn;
    }
}