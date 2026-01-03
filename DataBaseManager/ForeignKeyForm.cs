using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal partial class ForeignKeyForm : Form
    {
        private readonly MainForm mainForm;
        private readonly ServerConnectionManager serverConnectionManager;

        internal string ParentTable { get; private set; }
        internal string ChildTable { get; private set; }
        internal string ParentColumn { get; private set; }
        internal string ChildColumn { get; private set; }

        internal ForeignKeyForm(ServerConnectionManager serverConnectionManager, MainForm mainForm)
        {
            InitializeComponent();

            this.serverConnectionManager = serverConnectionManager;
            this.mainForm = mainForm;

            LoadTables();
        }

        private void LoadTables()
        {
            try
            {
                using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
                {
                    connection.Open();

                    const string query = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tableName = reader["TABLE_NAME"].ToString();
                            comboBoxParentTable.Items.Add(tableName);
                            comboBoxChildTable.Items.Add(tableName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке таблиц:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBoxParentTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadColumns(comboBoxParentTable, comboBoxParentColumn);
        }

        private void comboBoxChildTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadColumns(comboBoxChildTable, comboBoxChildColumn);
        }

        private void LoadColumns(ComboBox tableComboBox, ComboBox columnComboBox)
        {
            columnComboBox.Items.Clear();

            if (tableComboBox.SelectedItem is string tableName)
            {
                try
                {
                    using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
                    {
                        connection.Open();

                        // Используем параметризованный запрос, чтобы предотвратить SQL-инъекции.
                        // Вместо прямой подстановки значения в SQL-запрос, мы создаем параметр @TableName.
                        string query = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @TableName";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Задаем значение параметра @TableName через SqlParameter.
                            // Это надежный способ передачи значений, который предотвращает SQL-инъекции.
                            command.Parameters.AddWithValue("@TableName", tableName);

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    columnComboBox.Items.Add(reader["COLUMN_NAME"].ToString());
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке столбцов таблицы '{tableName}':\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (!ValidateSelections())
            {
                MessageBox.Show("Все поля должны быть заполнены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool ValidateSelections()
        {
            ParentTable = comboBoxParentTable.SelectedItem?.ToString();
            ChildTable = comboBoxChildTable.SelectedItem?.ToString();
            ParentColumn = comboBoxParentColumn.SelectedItem?.ToString();
            ChildColumn = comboBoxChildColumn.SelectedItem?.ToString();

            return !string.IsNullOrWhiteSpace(ParentTable) &&
                   !string.IsNullOrWhiteSpace(ChildTable) &&
                   !string.IsNullOrWhiteSpace(ParentColumn) &&
                   !string.IsNullOrWhiteSpace(ChildColumn);
        }
    }
}