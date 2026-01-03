using System;
using System.Collections.Generic;
using System.Management;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal partial class ServerConnectionForm : Form
    {
        internal string ServerName { get; private set; }

        internal ServerConnectionForm()
        {
            InitializeComponent();

            try
            {
                LoadSqlServers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить SQL-серверы: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSqlServers()
        {
            var sqlServers = GetSqlServers();
            comboBoxServerName.DataSource = sqlServers;
        }

        private List<string> GetSqlServers()
        {
            List<string> sqlServers = new List<string>();
            string serverName = Environment.MachineName;

            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Service WHERE Name LIKE 'MSSQL%'"))
            {
                foreach (ManagementObject service in searcher.Get())
                {
                    try
                    {
                        // Обычно имя службы имеет вид "MSSQL$INSTANCENAME" или "MSSQLSERVER" для экземпляра по умолчанию
                        string serviceName = service["Name"].ToString();
                        if (serviceName.Contains("$"))
                        {
                            sqlServers.Add(serverName + "\\" + serviceName.Split('$')[1]);
                        }
                        else
                        {
                            sqlServers.Add(serverName);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при получении SQL Server:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            return sqlServers;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            ServerName = comboBoxServerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(ServerName))
            {
                MessageBox.Show("Имя сервера не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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