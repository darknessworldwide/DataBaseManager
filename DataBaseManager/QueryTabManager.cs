using System;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ScintillaNET;

namespace DatabaseManager
{
    internal class QueryTabManager
    {
        private MainForm mainForm;
        private ServerConnectionManager serverConnectionManager;
        private TabControl tabControl;
        private TableLayoutPanel nestedTableLayoutPanel;
        private int queryTabCounter;

        public QueryTabManager(MainForm mainForm, ServerConnectionManager serverConnectionManager, TabControl tabControl, TableLayoutPanel nestedTableLayoutPanel)
        {
            this.mainForm = mainForm;
            this.serverConnectionManager = serverConnectionManager;
            this.tabControl = tabControl;
            this.nestedTableLayoutPanel = nestedTableLayoutPanel;
            queryTabCounter = 1;
        }

        public void CreateQueryTab()
        {
            string tabTitle = $"Запрос {queryTabCounter}";
            TabPage newTabPage = new TabPage(tabTitle) { Tag = "query" };

            Scintilla scintillaEditor = new Scintilla
            {
                Dock = DockStyle.Fill,
                Lexer = Lexer.Cpp,
            };

            InitializeScintilla(scintillaEditor);

            newTabPage.Controls.Add(scintillaEditor);
            tabControl.TabPages.Add(newTabPage);
            tabControl.SelectedTab = newTabPage;

            queryTabCounter++;
        }

        public void ExecuteQuery()
        {
            TabPage selectedTab = tabControl.SelectedTab;
            if (selectedTab?.Controls[0] is Scintilla scintillaEditor)
            {
                string query = scintillaEditor.Text;
                if (string.IsNullOrEmpty(query)) return;

                if (string.IsNullOrEmpty(mainForm.CurrentDatabaseName) && query.TrimStart().StartsWith("CREATE TABLE", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Выберите базу данных, в которой хотите создать таблицу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
                {
                    try
                    {
                        connection.Open();

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            if (query.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                            {
                                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                                using (DataTable dataTable = new DataTable())
                                {
                                    adapter.Fill(dataTable);

                                    RemoveOldResultsTabControl();

                                    TabControl resultsTabControl = CreateResultsTabControl(dataTable);
                                    nestedTableLayoutPanel.Controls.Add(resultsTabControl, 0, 1);

                                    nestedTableLayoutPanel.RowStyles[0].Height = 50;
                                    nestedTableLayoutPanel.RowStyles[1].Height = 50;
                                }
                            }
                            else
                            {
                                int rowsAffected = command.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show($"Запрос выполнен\nЗатронуто строк: {rowsAffected}", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show($"Запрос выполнен", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void SaveQueryToFile(string queryText)
        {
            //TabPage selectedTab = tabControl.SelectedTab;
            //if (selectedTab != null && selectedTab.Controls[0] is Scintilla scintillaEditor)
            //{
                //string queryText = scintillaEditor.Text;

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "SQL Files (*.sql)|*.sql|Text Files (*.txt)|*.txt";
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(saveFileDialog.FileName, queryText);
                        MessageBox.Show("Запрос сохранен", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            //}    
        }

        private TabControl CreateResultsTabControl(DataTable dataTable)
        {
            TabControl resultsTabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };

            TabPage resultTabPage = new TabPage("Результаты запроса");
            DataGridView dataGridViewResults = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = dataTable,
                AllowUserToAddRows = false,
                ReadOnly = true,
            };

            resultTabPage.Controls.Add(dataGridViewResults);
            resultsTabControl.TabPages.Add(resultTabPage);

            ContextMenuStrip resultsContextMenu = new ContextMenuStrip();
            resultsContextMenu.Items.Add("Закрыть", null, (s, e) => CloseResults());
            resultsTabControl.ContextMenuStrip = resultsContextMenu;

            return resultsTabControl;
        }

        private void RemoveOldResultsTabControl()
        {
            foreach (Control ctrl in nestedTableLayoutPanel.Controls)
            {
                if (ctrl is TabControl && ctrl != tabControl)
                {
                    nestedTableLayoutPanel.Controls.Remove(ctrl);
                    ctrl.Dispose();
                    break;
                }
            }
        }

        private void CloseResults()
        {
            RemoveOldResultsTabControl();

            nestedTableLayoutPanel.RowStyles[0].Height = 100;
            nestedTableLayoutPanel.RowStyles[1].Height = 0;
        }

        private void InitializeScintilla(Scintilla scintillaEditor)
        {
            scintillaEditor.StyleResetDefault();
            scintillaEditor.Styles[Style.Default].Font = "Consolas";
            scintillaEditor.Styles[Style.Default].Size = 10;
            scintillaEditor.StyleClearAll();

            scintillaEditor.Styles[Style.Sql.Comment].ForeColor = Color.Green;
            scintillaEditor.Styles[Style.Sql.Number].ForeColor = Color.Red;
            scintillaEditor.Styles[Style.Sql.String].ForeColor = Color.Brown;
            scintillaEditor.Styles[Style.Sql.Operator].ForeColor = Color.Black;
            scintillaEditor.Styles[Style.Sql.Identifier].ForeColor = Color.Blue;
            scintillaEditor.Styles[Style.Sql.Word].ForeColor = Color.Purple;
            scintillaEditor.Styles[Style.Sql.Word2].ForeColor = Color.DarkRed;

            string[] keywords0 = { "SELECT", "INSERT", "UPDATE", "DELETE", "FROM", "WHERE", "JOIN",
                                   "ON", "INNER", "OUTER", "LEFT", "RIGHT", "FULL", "GROUP", "BY",
                                   "HAVING", "ORDER", "ASC", "DESC" };

            string[] keywords1 = { "CREATE", "ALTER", "DROP", "TRUNCATE", "INDEX", "VIEW",
                                   "TABLE", "DATABASE" };

            scintillaEditor.SetKeywords(0, string.Join(" ", keywords0));
            scintillaEditor.SetKeywords(1, string.Join(" ", keywords1));
        }
    }
}
