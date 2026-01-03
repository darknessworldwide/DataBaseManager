using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal class TableStructureManager
    {
        private MainForm mainForm;
        private ServerConnectionManager serverConnectionManager;
        private TabControl tabControl;

        public TableStructureManager(MainForm mainForm, ServerConnectionManager serverConnectionManager, TabControl tabControl)
        {
            this.mainForm = mainForm;
            this.serverConnectionManager = serverConnectionManager;
            this.tabControl = tabControl;
        }

        public void ShowTableStructure(TreeView treeViewExplorer)
        {
            string tableName = mainForm.CurrentTableName;
            TabPage tabPage = new TabPage($"Структура: {tableName}");
            DataGridView gridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true
            };

            tabPage.Controls.Add(gridView);
            tabControl.TabPages.Add(tabPage);
            tabControl.SelectedTab = tabPage;

            SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName);
            string query = $"SELECT COLUMN_NAME, DATA_TYPE FROM {mainForm.CurrentDatabaseName}.INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}'";
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            using (DataTable tableStructure = new DataTable())
            {
                adapter.Fill(tableStructure);
                gridView.DataSource = tableStructure;
            }

            // Храним оригинальные данные для отслеживания изменений
            Dictionary<int, string> originalColumnNames = new Dictionary<int, string>();
            foreach (DataGridViewRow row in gridView.Rows)
            {
                if (row.Cells["COLUMN_NAME"].Value != null)
                {
                    originalColumnNames[row.Index] = row.Cells["COLUMN_NAME"].Value.ToString();
                }
            }

            HashSet<string> addedColumns = new HashSet<string>();

            gridView.CellValueChanged += (s, e) =>
            {
                string originalColumnName = originalColumnNames.ContainsKey(e.RowIndex) ? originalColumnNames[e.RowIndex] : null;
                string newColumnName = gridView.Rows[e.RowIndex].Cells["COLUMN_NAME"].Value?.ToString();
                string newDataType = gridView.Rows[e.RowIndex].Cells["DATA_TYPE"].Value?.ToString();

                if (e.ColumnIndex == gridView.Columns["COLUMN_NAME"].Index || e.ColumnIndex == gridView.Columns["DATA_TYPE"].Index)
                {
                    if (string.IsNullOrEmpty(newColumnName) || string.IsNullOrEmpty(newDataType)) return;

                    // Проверка: если имя изменилось, то это переименование столбца
                    if (originalColumnName != null && originalColumnName != newColumnName)
                    {
                        RenameColumnInTable(connection, tableName, originalColumnName, newColumnName, newDataType);
                        originalColumnNames[e.RowIndex] = newColumnName;
                    }
                    else if (originalColumnName == newColumnName && !addedColumns.Contains(newColumnName))
                    {
                        // Изменение типа данных для существующего столбца
                        ChangeColumnType(connection, tableName, newColumnName, newDataType);
                    }
                    else if (!ColumnExistsInTable(connection, tableName, newColumnName))
                    {
                        // Добавление нового столбца
                        AddNewColumnToTable(connection, tableName, newColumnName, newDataType);
                        addedColumns.Add(newColumnName);
                        originalColumnNames[e.RowIndex] = newColumnName;
                    }
                }
            };

            gridView.UserDeletingRow += (s, e) =>
            {
                string columnName = e.Row.Cells["COLUMN_NAME"].Value?.ToString();

                if (!string.IsNullOrEmpty(columnName))
                {
                    DialogResult confirmResult = MessageBox.Show(
                        $"Вы уверены, что хотите удалить столбец '{columnName}' из таблицы {tableName}?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (confirmResult == DialogResult.Yes)
                    {
                        RemoveColumnFromTable(connection, tableName, columnName);
                    }
                    else
                    {
                        e.Cancel = true;
                    }
                }
            };
        }

        private void RenameColumnInTable(SqlConnection connection, string tableName, string oldColumnName, string newColumnName, string dataType)
        {
            try
            {
                connection.Open();

                string renameColumnQuery = $"EXEC sp_rename '{tableName}.{oldColumnName}', '{newColumnName}', 'COLUMN'";
                using (SqlCommand command = new SqlCommand(renameColumnQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                connection.Close();

                ChangeColumnType(connection, tableName, newColumnName, dataType);
            }
            catch (Exception ex)
            {
                connection.Close();
                MessageBox.Show(ex.Message, "Ошибка при переименовании столбца", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangeColumnType(SqlConnection connection, string tableName, string columnName, string dataType)
        {
            try
            {
                connection.Open();

                string alterColumnQuery = $"ALTER TABLE {tableName} ALTER COLUMN [{columnName}] {dataType}";
                using (SqlCommand command = new SqlCommand(alterColumnQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
                MessageBox.Show(ex.Message, "Ошибка при изменении типа данных столбца", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CreateForeignKey(string parentTable, string childTable, string parentColumn, string childColumn)
        {
            using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
            {
                try
                {
                    connection.Open();
                    string query = $@"
                ALTER TABLE {childTable}
                ADD CONSTRAINT FK_{childTable}_{parentTable}
                FOREIGN KEY ({childColumn})
                REFERENCES {parentTable}({parentColumn})";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    connection.Close();
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RemoveColumnFromTable(SqlConnection connection, string tableName, string columnName)
        {
            try
            {
                connection.Open();

                string dropColumnQuery = $"ALTER TABLE {tableName} DROP COLUMN [{columnName}]";
                using (SqlCommand command = new SqlCommand(dropColumnQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ColumnExistsInTable(SqlConnection connection, string tableName, string columnName)
        {
            try
            {
                connection.Open();

                string checkColumnQuery = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}' AND COLUMN_NAME = '{columnName}'";
                using (SqlCommand command = new SqlCommand(checkColumnQuery, connection))
                {
                    int count = (int)command.ExecuteScalar();
                    connection.Close();

                    if (count > 0)
                    {
                        MessageBox.Show($"В таблице уже есть столбец с именем {columnName}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                connection.Close();
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
        }

        private void AddNewColumnToTable(SqlConnection connection, string tableName, string columnName, string dataType)
        {
            try
            {
                connection.Open();

                string alterTableQuery = $"ALTER TABLE {tableName} ADD [{columnName}] {dataType}";
                using (SqlCommand command = new SqlCommand(alterTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void EditTableData(TreeView treeViewExplorer)
        {
            string tableName = mainForm.CurrentTableName;
            TabPage tabPage = new TabPage($"Данные: {tableName}");
            DataGridView gridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true
            };

            tabPage.Controls.Add(gridView);
            tabControl.TabPages.Add(tabPage);
            tabControl.SelectedTab = tabPage;

            SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName);
            SqlDataAdapter adapter = new SqlDataAdapter($"SELECT * FROM {tableName}", connection);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
            DataTable tableData = new DataTable();
            adapter.Fill(tableData);

            gridView.DataSource = tableData;

            gridView.RowValidated += (s, e) =>
            {
                try
                {
                    adapter.Update(tableData);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }
    }
}
