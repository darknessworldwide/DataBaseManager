using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal class DatabaseManager
    {
        private ServerConnectionManager serverConnectionManager;

        public DatabaseManager(ServerConnectionManager serverConnectionManager)
        {
            this.serverConnectionManager = serverConnectionManager;
        }

        public bool LoadDatabases(TreeView treeView)
        {
            treeView.Nodes.Clear();

            List<string> databases = GetDatabases();
            if (databases == null) return false;

            TreeNode serverNode = new TreeNode(serverConnectionManager.ServerName) { Tag = "server" };
            serverNode.ImageIndex = 3;
            treeView.Nodes.Add(serverNode);

            foreach (string databaseName in databases)
            {
                TreeNode databaseNode = new TreeNode(databaseName) { Tag = "database" };
                databaseNode.ImageIndex = 2;

                TreeNode tablesNode = new TreeNode("Таблицы") { Tag = "tables" };
                tablesNode.ImageIndex = 1;
                databaseNode.Nodes.Add(tablesNode);

                TableManager tableManager = new TableManager(serverConnectionManager, databaseName);
                tableManager.LoadTables(tablesNode);

                serverNode.Nodes.Add(databaseNode);
            }

            serverNode.Expand();
            return true;
        }

        private List<string> GetDatabases()
        {
            List<string> databases = new List<string>();

            using (SqlConnection connection = serverConnectionManager.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = "SELECT name FROM sys.databases WHERE database_id > 4";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            databases.Add(reader.GetString(0));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }

            return databases;
        }

        public bool CreateDatabase()
        {
            using (DatabaseNameForm databaseNameForm = new DatabaseNameForm())
            {
                if (databaseNameForm.ShowDialog() == DialogResult.OK)
                {
                    string databaseName = databaseNameForm.DatabaseName;
                    using (SqlConnection connection = serverConnectionManager.GetConnection())
                    {
                        try
                        {
                            connection.Open();

                            string query = $"CREATE DATABASE [{databaseName}]";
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
                }
                return false;
            }
        }

        public bool RemoveDatabase(string databaseName)
        {
            DialogResult confirmResult = MessageBox.Show(
                $"Вы уверены, что хотите удалить базу данных '{databaseName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmResult == DialogResult.Yes)
            {
                using (SqlConnection connection = serverConnectionManager.GetConnection())
                {
                    try
                    {
                        connection.Open();

                        string query = $"ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{databaseName}];";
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
            }
            return false;
        }

        public bool RenameDatabase(string oldName, string newName)
        {
            using (SqlConnection connection = serverConnectionManager.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = $@"USE master;
                                    ALTER DATABASE {oldName} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                                    ALTER DATABASE {oldName} MODIFY NAME = {newName};
                                    ALTER DATABASE {newName} SET MULTI_USER;";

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
    }
}
