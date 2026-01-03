using System;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal partial class DatabaseNameForm : Form
    {
        internal string DatabaseName { get; private set; }

        internal DatabaseNameForm()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            DatabaseName = textBoxDatabaseName.Text.Trim();

            if (string.IsNullOrWhiteSpace(DatabaseName))
            {
                MessageBox.Show("Имя базы данных не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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