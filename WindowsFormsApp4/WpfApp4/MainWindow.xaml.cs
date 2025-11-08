using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        private SqlDataReader reader;
        private DataTable table;
        private SqlConnection conn;
        string cs = "";

        public MainWindow()
        {
            InitializeComponent();
            conn = new SqlConnection();
            cs = ConfigurationManager
                .ConnectionStrings["MyConnString"]
                .ConnectionString;
            conn.ConnectionString = cs;
        }

        private void ExecButton_Click(object sender, RoutedEventArgs e)
        {
            string query = InputTextBox.Text;

            try
            {
                SqlCommand comm = new SqlCommand();
                comm.CommandText = query;
                comm.Connection = conn;

                ResultsDataGrid.ItemsSource = null; 
                conn.Open();

                table = new DataTable();
                reader = comm.ExecuteReader();

                int line = 0;
                do
                {
                    while (reader.Read())
                    {
                        if (line == 0)
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                table.Columns.Add(reader.GetName(i));
                            }
                            line++;
                        }
                        DataRow row = table.NewRow();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row[i] = reader.GetValue(i);
                        }
                        table.Rows.Add(row);
                    }
                } while (reader.NextResult());

                ResultsDataGrid.ItemsSource = table.DefaultView;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Запрос выполнен. Получено {table.Rows.Count} строк(и).");
                sb.AppendLine("Названия колонок:");
                foreach (DataColumn col in table.Columns)
                {
                    sb.AppendLine($"- {col.ColumnName}");
                }
                sb.AppendLine("Данные:");
                foreach (DataRow row in table.Rows)
                {
                    sb.AppendLine(string.Join(", ", row.ItemArray));
                }

                MessageBox.Show(sb.ToString(), "Результат выполнения");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message, "Ошибка");
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                if (reader != null)
                    reader.Close();
            }
        }
    }
}