using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace DatabaseManager
{
    internal class DataTransferManager
    {
        private MainForm mainForm;
        private ServerConnectionManager serverConnectionManager;

        public DataTransferManager(MainForm mainForm, ServerConnectionManager serverConnectionManager) 
        {
            this.mainForm = mainForm;
            this.serverConnectionManager = serverConnectionManager;
        }

        public void ImportDatabase(string filePath)
        {
            string sqlScript = File.ReadAllText(filePath);
            // Разделяем команды по символу ';'
            string[] sqlCommands = sqlScript.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
            {
                connection.Open();

                foreach (string commandText in sqlCommands)
                {
                    // Убираем пробелы и новые строки
                    string trimmedCommand = commandText.Trim();
                    if (!string.IsNullOrEmpty(trimmedCommand))
                    {
                        try
                        {
                            using (SqlCommand command = new SqlCommand(trimmedCommand, connection))
                            {
                                command.ExecuteNonQuery();
                            }
                        }
                        catch (SqlException ex)
                        {
                            // Логируем ошибку или обрабатываем ее по своему усмотрению
                            MessageBox.Show($"Ошибка при выполнении команды: {trimmedCommand}\n\n{ex.Message}");
                        }
                    }
                }
            }
        }

        public void ImportTableFromCSV(string filePath, string tableName)
        {
            DataTable dataTable = new DataTable();

            using (StreamReader sr = new StreamReader(filePath))
            {
                string[] headers = sr.ReadLine().Split(',');
                foreach (string header in headers)
                {
                    dataTable.Columns.Add(header);
                }

                while (!sr.EndOfStream)
                {
                    string[] rows = sr.ReadLine().Split(',');
                    DataRow dr = dataTable.NewRow();
                    for (int i = 0; i < headers.Length; i++)
                    {
                        dr[i] = rows[i];
                    }
                    dataTable.Rows.Add(dr);
                }
            }

            using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
            {
                connection.Open();

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.DestinationTableName = tableName;

                    // Добавление маппинга столбцов, чтобы имена в dataTable совпадали с именами в таблице базы данных
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                    }

                    bulkCopy.WriteToServer(dataTable);
                }
            }
        }


        public void ExportDatabase(string filePath)
        {
            using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
            {
                connection.Open();

                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    // Получение списка таблиц
                    DataTable tables = connection.GetSchema("Tables");

                    foreach (DataRow table in tables.Rows)
                    {
                        string tableName = table["TABLE_NAME"].ToString();

                        // Получение схемы таблицы
                        ExportTableSchema(writer, connection, tableName);

                        // Получение данных таблицы
                        ExportTableData(writer, connection, tableName);
                    }
                }
            }
        }

        private void ExportTableSchema(StreamWriter writer, SqlConnection connection, string tableName)
        {
            // Получаем информацию о столбцах
            string schemaQuery = $"SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH " +
                                 $"FROM INFORMATION_SCHEMA.COLUMNS " +
                                 $"WHERE TABLE_NAME = '{tableName}'";

            using (SqlCommand command = new SqlCommand(schemaQuery, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                writer.WriteLine($"-- Схема таблицы {tableName}");
                writer.WriteLine($"CREATE TABLE {tableName} (");

                List<string> columnDefinitions = new List<string>();
                while (reader.Read())
                {
                    string columnName = reader["COLUMN_NAME"].ToString();
                    string dataType = reader["DATA_TYPE"].ToString();
                    string maxLength = reader["CHARACTER_MAXIMUM_LENGTH"] != DBNull.Value ?
                        $"({reader["CHARACTER_MAXIMUM_LENGTH"]})" : "";

                    columnDefinitions.Add($"    {columnName} {dataType}{maxLength}");
                }

                writer.WriteLine(string.Join(",\n", columnDefinitions));
                writer.WriteLine(");");
                writer.WriteLine();
            }
        }

        private void ExportTableData(StreamWriter writer, SqlConnection connection, string tableName)
        {
            // Получаем данные из таблицы
            string dataQuery = $"SELECT * FROM {tableName}";

            using (SqlCommand command = new SqlCommand(dataQuery, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                writer.WriteLine($"-- Данные таблицы {tableName}");

                while (reader.Read())
                {
                    List<string> values = new List<string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        values.Add(reader[i] != DBNull.Value ? $"'{reader[i].ToString().Replace("'", "''")}'" : "NULL");
                    }

                    writer.WriteLine($"INSERT INTO {tableName} VALUES ({string.Join(", ", values)});");
                }

                writer.WriteLine();
            }
        }

        public void ExportTableToCSV(string filePath, string tableName)
        {
            using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
            {
                connection.Open();
                SqlCommand command = new SqlCommand($"SELECT * FROM {tableName}", connection);
                SqlDataReader reader = command.ExecuteReader();

                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        sw.Write(reader.GetName(i));
                        if (i < reader.FieldCount - 1) sw.Write(",");
                    }
                    sw.WriteLine();

                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            sw.Write(reader[i]);
                            if (i < reader.FieldCount - 1) sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }
            }
        }

        public List<string> GetTableNames()
        {
            List<string> tableNames = new List<string>();
            using (SqlConnection connection = serverConnectionManager.GetConnection(mainForm.CurrentDatabaseName))
            {
                connection.Open();
                DataTable schema = connection.GetSchema("Tables");
                foreach (DataRow row in schema.Rows)
                {
                    tableNames.Add(row["TABLE_NAME"].ToString());
                }
            }
            return tableNames;
        }
    }
}
