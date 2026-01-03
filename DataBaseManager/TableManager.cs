using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal class TableManager
    {
        private ServerConnectionManager serverConnectionManager;
        private string databaseName;

        public TableManager(ServerConnectionManager serverConnectionManager, string databaseName)
        {
            this.serverConnectionManager = serverConnectionManager;
            this.databaseName = databaseName;
        }

        public void SetDatabaseName(string newDatabaseName)
        {
            databaseName = newDatabaseName;
        }

        public void LoadTables(TreeNode tablesNode)
        {
            using (SqlConnection connection = serverConnectionManager.GetConnection(databaseName))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string tableName = reader.GetString(0);
                            TreeNode tableNode = new TreeNode(tableName) { Tag = "table" };
                            tableNode.ImageIndex = 0;
                            tablesNode.Nodes.Add(tableNode);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void CreateTable(TabControl tabControl)
        {
            TabPage newTableTab = new TabPage("Новая таблица") { Tag = "tableСreation" };
            DataGridView dataGridView = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true
            };

            dataGridView.Columns.Add("ColumnName", "Имя");
            dataGridView.Columns.Add("ColumnType", "Тип");
            dataGridView.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "ColumnNotNull", HeaderText = "НП" });
            dataGridView.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "ColumnPrimaryKey", HeaderText = "ПК" });
            dataGridView.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "ColumnAutoIncrement", HeaderText = "АИ" });
            dataGridView.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "ColumnUnique", HeaderText = "У" });

            newTableTab.Controls.Add(dataGridView);

            tabControl.TabPages.Add(newTableTab);
            tabControl.SelectedTab = newTableTab;
        }

        public List<TableField> GetFieldsFromGridView(DataGridView gridView)
        {
            List<TableField> fields = new List<TableField>();

            foreach (DataGridViewRow row in gridView.Rows)
            {
                if (row.IsNewRow) continue;

                string fieldName = row.Cells["ColumnName"].Value?.ToString();
                string fieldType = row.Cells["ColumnType"].Value?.ToString();
                bool isNotNull = Convert.ToBoolean(row.Cells["ColumnNotNull"].Value ?? false);
                bool isPrimaryKey = Convert.ToBoolean(row.Cells["ColumnPrimaryKey"].Value ?? false);
                bool isAutoIncrement = Convert.ToBoolean(row.Cells["ColumnAutoIncrement"].Value ?? false);
                bool isUnique = Convert.ToBoolean(row.Cells["ColumnUnique"].Value ?? false);

                fields.Add(new TableField
                {
                    Name = fieldName,
                    Type = fieldType,
                    IsNotNull = isNotNull,
                    IsPrimaryKey = isPrimaryKey,
                    IsAutoIncrement = isAutoIncrement,
                    IsUnique = isUnique
                });
            }

            return fields;
        }

        private bool TableExists(SqlConnection connection, string schema, string tableName)
        {
            string query = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = @Schema AND TABLE_NAME = @TableName";
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Schema", schema);
                cmd.Parameters.AddWithValue("@TableName", tableName);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public bool RemoveTable(string tableName)
        {
            DialogResult confirmResult = MessageBox.Show(
                $"Вы уверены, что хотите удалить таблицу '{tableName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmResult == DialogResult.Yes)
            {
                using (SqlConnection connection = serverConnectionManager.GetConnection(databaseName))
                {
                    try
                    {
                        connection.Open();

                        string schema = "dbo"; // Укажите схему таблицы, если она отличается

                        if (!TableExists(connection, schema, tableName))
                        {
                            MessageBox.Show($"Таблица '{schema}.{tableName}' не существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }

                        string query = $"DROP TABLE {tableName}";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                        return true;
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        MessageBox.Show(
                            "Таблица имеет внешние зависимости и не может быть удалена",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            return false;
        }

        public bool RenameTable(string oldName, string newName)
        {
            using (SqlConnection connection = serverConnectionManager.GetConnection(databaseName))
            {
                try
                {
                    connection.Open();

                    string query = $"EXEC sp_rename '{oldName}', '{newName}'";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return false;
        }

        public string GenerateCreateTableQuery(string tableName, List<TableField> fields)
        {
            StringBuilder query = new StringBuilder($"CREATE TABLE {tableName} (\n");

            foreach (TableField field in fields)
            {
                query.Append($"{field.Name} {field.Type}");
                if (field.IsNotNull) query.Append(" NOT NULL");
                if (field.IsPrimaryKey) query.Append(" PRIMARY KEY");
                if (field.IsAutoIncrement) query.Append(" IDENTITY");
                if (field.IsUnique) query.Append(" UNIQUE");
                query.Append(",\n");
            }

            query.Length -= 2;
            query.Append("\n);");
            
            return query.ToString();
        }
    }
}
