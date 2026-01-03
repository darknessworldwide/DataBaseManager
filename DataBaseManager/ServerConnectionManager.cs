using System.Data.SqlClient;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal class ServerConnectionManager
    {
        private string connectionString;
        public string ServerName { get; private set; }

        public ServerConnectionManager()
        {
            UpdateConnectionString();
        }

        private void UpdateServerName(string newServerName)
        {
            ServerName = newServerName;
            UpdateConnectionString();
        }

        private void UpdateConnectionString()
        {
            connectionString = $"Server={ServerName}; Integrated Security=true; MultipleActiveResultSets=True;";
        }

        public SqlConnection GetConnection(string databaseName = null)
        {
            string fullConnectionString = databaseName == null ? connectionString : $"{connectionString} Database={databaseName};";
            return new SqlConnection(fullConnectionString);
        }

        public bool ConnectServer()
        {
            using (ServerConnectionForm serverConnectionForm = new ServerConnectionForm())
            {
                if (serverConnectionForm.ShowDialog() == DialogResult.OK)
                {
                    ServerName = serverConnectionForm.ServerName;
                    UpdateServerName(ServerName);
                    return true;
                }
            }
            return false;
        }
    }
}
