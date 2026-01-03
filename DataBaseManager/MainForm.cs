using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace DatabaseManager
{
    public partial class MainForm : Form
    {
        bool isConnected;

        private ServerConnectionManager serverConnectionManager;
        private DatabaseManager databaseManager;
        private TableManager tableManager;
        private QueryTabManager queryTabManager;
        private TableStructureManager tableStructureManager;
        private DataTransferManager dataTransferManager;

        public string CurrentDatabaseName { get; set; }
        public string CurrentTableName { get; set; }

        public MainForm()
        {
            InitializeComponent();

            isConnected = false;

            serverConnectionManager = new ServerConnectionManager();
            databaseManager = new DatabaseManager(serverConnectionManager);
            tableManager = new TableManager(serverConnectionManager, CurrentDatabaseName);
            tableStructureManager = new TableStructureManager(this, serverConnectionManager, tabControl);
            queryTabManager = new QueryTabManager(this, serverConnectionManager, tabControl, nestedTableLayoutPanel);
            dataTransferManager = new DataTransferManager(this, serverConnectionManager);
        }

        private void ToggleButtons(bool isEnable)
        {
            toolStripButtonRemoveForeignKey.Enabled = isEnable;
            toolStripButtonCreateForeignKey.Enabled = isEnable;
            toolStripButtonExecuteQuery.Enabled = isEnable;
            toolStripButtonRefresh.Enabled = isEnable;
            toolStripButtonCreateDatabase.Enabled = isEnable;
            menuStripItemImport.Enabled = isEnable;
            menuStripItemExport.Enabled = isEnable;

            if (isEnable)
            {
                treeViewExplorer.ContextMenuStrip = contextMenuStripTreeViewExplorer;
            }
            else
            {
                treeViewExplorer.ContextMenuStrip = null;
            }
        }

        private void ConnectServer(object sender, EventArgs e)
        {
            if (serverConnectionManager.ConnectServer())
            {
                if (LoadDatabases())
                {
                    isConnected = true;
                    ToggleButtons(isConnected);
                }
                else
                {
                    isConnected = false;
                    ToggleButtons(isConnected);
                }
            }
            else
            {
                if (!isConnected) ToggleButtons(isConnected);
            }
        }

        private bool LoadDatabases()
        {
            return databaseManager.LoadDatabases(treeViewExplorer);
        }

        private void RemoveItem()
        {
            if (CurrentTableName != null)
            {
                tableManager.SetDatabaseName(CurrentDatabaseName);
                if (tableManager.RemoveTable(CurrentTableName)) LoadDatabases();
            }
            else if (CurrentDatabaseName != null)
            {
                if (databaseManager.RemoveDatabase(CurrentDatabaseName)) LoadDatabases();
            }
        }

        private void menuStripImportDatabase_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "SQL Files (*.sql)|*.sql"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                dataTransferManager.ImportDatabase(openFileDialog.FileName);
                MessageBox.Show("База данных успешно импортирована.");
            }
        }

        private void menuStripItemImportTable_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Получение списка таблиц
                var tables = dataTransferManager.GetTableNames();

                // Открытие диалогового окна для выбора таблицы
                using (Form tableSelectionForm = new Form())
                {
                    ComboBox tableComboBox = new ComboBox { DataSource = tables, Dock = DockStyle.Fill };
                    Button confirmButton = new Button { Text = "OK", Dock = DockStyle.Bottom };

                    // Устанавливаем DialogResult для кнопки, чтобы форма закрылась с DialogResult.OK при нажатии
                    confirmButton.DialogResult = DialogResult.OK;
                    tableSelectionForm.AcceptButton = confirmButton;

                    tableSelectionForm.Controls.Add(tableComboBox);
                    tableSelectionForm.Controls.Add(confirmButton);

                    // Устанавливаем DialogResult для формы, если кнопка "OK" была нажата
                    if (tableSelectionForm.ShowDialog() == DialogResult.OK)
                    {
                        string tableName = tableComboBox.SelectedItem.ToString();
                        dataTransferManager.ImportTableFromCSV(openFileDialog.FileName, tableName);
                        MessageBox.Show("Таблица успешно импортирована.");
                    }
                }
            }
        }

        private void menuStripExportDatabase_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "SQL Files (*.sql)|*.sql"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                dataTransferManager.ExportDatabase(saveFileDialog.FileName);
                MessageBox.Show("База данных успешно экспортирована.");
            }
        }

        private void menuStripItemExportTable_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string tableName = CurrentTableName;
                dataTransferManager.ExportTableToCSV(saveFileDialog.FileName, tableName);
                MessageBox.Show("Таблица успешно экспортирована.");
            }
        }

        private void menuStripItemExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripButtonCreateQuery_Click(object sender, EventArgs e)
        {
            queryTabManager.CreateQueryTab();
        }

        private void toolStripButtonExecuteQuery_Click(object sender, EventArgs e)
        {
            queryTabManager.ExecuteQuery();
        }

        private void CreateDatabase(object sender, EventArgs e)
        {
            if (databaseManager.CreateDatabase()) LoadDatabases();
        }

        private void contextMenuStripCreateTable_Click(object sender, EventArgs e)
        {
            tableManager = new TableManager(serverConnectionManager, CurrentDatabaseName);
            tableManager.CreateTable(tabControl);
        }

        private void contextMenuStripProject_Click(object sender, EventArgs e)
        {
            tableStructureManager.ShowTableStructure(treeViewExplorer);
        }

        private void contextMenuStripEditData_Click(object sender, EventArgs e)
        {
            tableStructureManager.EditTableData(treeViewExplorer);
        }

        private void contextMenuStripRename_Click(object sender, EventArgs e)
        {
            TreeNode selectedNode = treeViewExplorer.SelectedNode;
            selectedNode?.BeginEdit();
        }

        private void contextMenuStripRemove_Click(object sender, EventArgs e)
        {
            RemoveItem();
        }

        private void RefreshTreeViewExplorer(object sender, EventArgs e)
        {
            LoadDatabases();
        }

        private void contextMenuStripTabControlSave_Click(object sender, EventArgs e)
        {
            TabPage selectedTab = tabControl.SelectedTab;
            if (selectedTab != null)
            {
                if (selectedTab.Tag?.ToString() == "tableСreation")
                {
                    using (TableNameForm tableNameForm = new TableNameForm())
                    {
                        if (tableNameForm.ShowDialog() == DialogResult.OK)
                        {
                            string tableName = tableNameForm.TableName;

                            DataGridView dataGridView = (DataGridView)selectedTab.Controls[0];
                            List<TableField> fields = tableManager.GetFieldsFromGridView(dataGridView);

                            if (fields != null)
                            {
                                using (SqlConnection connection = serverConnectionManager.GetConnection(CurrentDatabaseName))
                                {
                                    try
                                    {
                                        connection.Open();

                                        string query = tableManager.GenerateCreateTableQuery(tableName, fields);
                                        using (SqlCommand command = new SqlCommand(query, connection))
                                        {
                                            command.ExecuteNonQuery();
                                        }

                                        contextMenuStripTabControlClose_Click(sender, e);
                                        LoadDatabases();
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }
                    }
                }
                else if (selectedTab.Tag?.ToString() == "query")
                {
                    string queryText = selectedTab.Controls[0].Text;
                    queryTabManager.SaveQueryToFile(queryText);
                }
            }
        }

        private void contextMenuStripTabControlClose_Click(object sender, EventArgs e)
        {
            TabPage selectedTab = tabControl.SelectedTab;
            if (selectedTab != null)
            {
                tabControl.TabPages.Remove(selectedTab);
            }
        }

        private void toolStripButtonCreateForeignKey_Click(object sender, EventArgs e)
        {
            ForeignKeyForm foreignKeyForm = new ForeignKeyForm(serverConnectionManager, this);
            if (foreignKeyForm.ShowDialog() == DialogResult.OK)
            {
                tableStructureManager.CreateForeignKey(
                    foreignKeyForm.ParentTable,
                    foreignKeyForm.ChildTable,
                    foreignKeyForm.ParentColumn,
                    foreignKeyForm.ChildColumn);
            }
        }

        private void TreeViewExplorer_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                TreeNode nodeUnderMouse = treeViewExplorer.GetNodeAt(e.Location);
                if (nodeUnderMouse != null)
                {
                    treeViewExplorer.SelectedNode = nodeUnderMouse;
                }
                else
                {
                    toolStripMenuItemCreate.DropDownItems["contextMenuStripCreateTable"].Enabled = false;
                    contextMenuStripTreeViewExplorer.Items["contextMenuStripRename"].Enabled = false;
                    contextMenuStripTreeViewExplorer.Items["contextMenuStripRemove"].Enabled = false;
                    contextMenuStripTreeViewExplorer.Items["contextMenuStripProject"].Enabled = false;
                    contextMenuStripTreeViewExplorer.Items["contextMenuStripEditData"].Enabled = false;
                }
            }
        }

        private void TreeViewExplorer_AfterSelect(object sender, TreeViewEventArgs e)
        {
            UpdateContextMenuItems(e.Node);

            TreeNode selectedNode = treeViewExplorer.SelectedNode;
            if (selectedNode != null)
            {
                if (selectedNode.Tag.ToString() == "server")
                {
                    selectedNode.SelectedImageIndex = 3;
                }
                else if (selectedNode.Tag.ToString() == "database")
                {
                    selectedNode.SelectedImageIndex = 2;
                    CurrentDatabaseName = selectedNode.Text;
                    CurrentTableName = null;
                }
                else if (selectedNode.Tag.ToString() == "tables")
                {
                    selectedNode.SelectedImageIndex = 1;
                    CurrentDatabaseName = selectedNode.Parent.Text;
                    CurrentTableName = null;
                }
                else if (selectedNode.Tag.ToString() == "table")
                {
                    selectedNode.SelectedImageIndex = 0;
                    CurrentDatabaseName = selectedNode.Parent.Parent.Text;
                    CurrentTableName = selectedNode.Text;
                }
            }
            else
            {
                CurrentDatabaseName = null;
                CurrentTableName = null;
            }
        }

        private void UpdateContextMenuItems(TreeNode selectedNode)
        {
            bool isServerNode = selectedNode.Tag?.ToString() == "server";
            bool isDatabaseNode = selectedNode.Tag?.ToString() == "database";
            bool isTablesNode = selectedNode.Tag?.ToString() == "tables";
            bool isTableNode = selectedNode.Tag?.ToString() == "table";

            toolStripMenuItemCreate.DropDownItems["contextMenuStripCreateTable"].Enabled = !isServerNode;

            contextMenuStripTreeViewExplorer.Items["contextMenuStripRename"].Enabled = !(isServerNode || isTablesNode);
            contextMenuStripTreeViewExplorer.Items["contextMenuStripRemove"].Enabled = !(isServerNode || isTablesNode);

            contextMenuStripTreeViewExplorer.Items["contextMenuStripProject"].Enabled = isTableNode;
            contextMenuStripTreeViewExplorer.Items["contextMenuStripEditData"].Enabled = isTableNode;
        }

        private void TreeViewExplorer_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label == null) return; // Если пользователь отменил редактирование (например, нажав клавишу Esc или кликнув вне поля редактирования)

            string oldName = e.Node.Text;
            string newName = e.Label.Trim();

            if (string.IsNullOrEmpty(newName) || newName == oldName)
            {
                e.CancelEdit = true;
                return;
            }

            if (e.Node.Tag.ToString() == "database")
            {
                if (databaseManager.RenameDatabase(oldName, newName)) CurrentDatabaseName = newName;
            }
            else if (e.Node.Tag.ToString() == "table")
            {
                tableManager.SetDatabaseName(CurrentDatabaseName);
                if (tableManager.RenameTable(oldName, newName)) CurrentTableName = newName;
            }
        }

        private void TabControl_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                for (int i = 0; i < tabControl.TabCount; i++)
                {
                    Rectangle tabRect = tabControl.GetTabRect(i);

                    if (tabRect.Contains(e.Location))
                    {
                        tabControl.SelectedIndex = i;

                        contextMenuStripTabControl.Items["contextMenuStripTabControlSave"].Enabled = false;
                        if (tabControl.SelectedTab.Tag?.ToString() == "tableСreation" || tabControl.SelectedTab.Tag?.ToString() == "query")
                        {
                            contextMenuStripTabControl.Items["contextMenuStripTabControlSave"].Enabled = true;
                        }

                        contextMenuStripTabControl.Show(tabControl, e.Location);
                        break;
                    }
                }
            }
        }

        public List<string> GetForeignKeys(string tableName)
        {
            var foreignKeys = new List<string>();

            string query = @"
                SELECT constraint_name 
                FROM information_schema.table_constraints 
                WHERE table_name = @TableName AND constraint_type = 'FOREIGN KEY'";

            using (SqlConnection connection = serverConnectionManager.GetConnection(CurrentDatabaseName))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TableName", tableName);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            foreignKeys.Add(reader["constraint_name"].ToString());
                        }
                    }
                }
            }

            return foreignKeys;
        }

        private void ShowDeleteForeignKeyDialog(string tableName)
        {
            var foreignKeys = GetForeignKeys(tableName);

            if (foreignKeys.Count == 0)
            {
                MessageBox.Show("Для этой таблицы нет внешних ключей.", "Удаление связи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Form deleteForeignKeyForm = new Form())
            {
                deleteForeignKeyForm.Text = "Удаление связи";
                ComboBox comboBoxForeignKeys = new ComboBox { DataSource = foreignKeys, Dock = DockStyle.Top };
                Button confirmButton = new Button { Text = "Удалить", Dock = DockStyle.Bottom };
                deleteForeignKeyForm.Controls.Add(comboBoxForeignKeys);
                deleteForeignKeyForm.Controls.Add(confirmButton);

                confirmButton.Click += (s, e) =>
                {
                    string selectedForeignKey = comboBoxForeignKeys.SelectedItem?.ToString();
                    if (!string.IsNullOrEmpty(selectedForeignKey))
                    {
                        if (RemoveForeignKey(tableName, selectedForeignKey))
                        {
                            deleteForeignKeyForm.DialogResult = DialogResult.OK;
                            deleteForeignKeyForm.Close();
                        }
                    }
                };

                deleteForeignKeyForm.ShowDialog();
            }
        }

        public bool RemoveForeignKey(string tableName, string foreignKeyName)
        {
            using (SqlConnection connection = serverConnectionManager.GetConnection(CurrentDatabaseName))
            {
                try
                {
                    connection.Open();

                    string query = $"ALTER TABLE {tableName} DROP CONSTRAINT {foreignKeyName}";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Связь успешно удалена.", "Удаление связи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении связи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                
            }
        }

        private void toolStripButtonRemoveForeignKey_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(CurrentTableName))
            {
                ShowDeleteForeignKeyDialog(CurrentTableName);
            }
            else
            {
                MessageBox.Show("Выберите таблицу для удаления связи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
