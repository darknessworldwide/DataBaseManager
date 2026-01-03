using System;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal partial class TableNameForm : Form
    {
        internal string TableName { get; private set; }

        internal TableNameForm()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            TableName = textBoxTableName.Text.Trim();

            if (string.IsNullOrWhiteSpace(TableName))
            {
                MessageBox.Show("Имя таблицы не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
