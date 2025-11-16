using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Windows.Forms;

namespace StoreLab
{
    internal class DBWorker
    {
        private string connection_string;
        private string db_provider;
        private List<object> fields_lst;
        private string query;
        private string query_init_data;
        private string query_sandbox;
        public string Query_sandbox { get { return query_sandbox; } }
        public DBWorker(string db_filename)
        {
            connection_string = $"Data Source = {db_filename};";
            query = $"CREATE TABLE IF NOT EXISTS Store (id INTEGER PRIMARY KEY AUTOINCREMENT ";
            query_init_data = $"INSERT INTO Store (";
            //query_init_data = $"INSERT INTO Store VALUES (";
            fields_lst = new List<object>();
            query_sandbox = string.Empty;
        }
        public void DropTable()
        {
            string query_drop = $"DROP TABLE IF EXISTS Store;";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                query_sandbox += $"\r\n{query_drop}";
                SQLiteCommand cmd_drop = new SQLiteCommand(query_drop, conn);
                cmd_drop.ExecuteNonQuery();
            }
        }
        public void initDB_sqlite(params object[] _fields)
        {
            for (int i = 0; i < _fields.Length; i++)
            {
                query += $", colunm_{i} BLOB ";
                query_init_data += $"colunm_{i},";
                fields_lst.Add(_fields[i]);
            }
            query += ");";
            query_init_data = query_init_data.Trim(',') ;
            query_init_data += ") VALUES (";
            using (SQLiteConnection conn = new SQLiteConnection(connection_string))
            {
                conn.Open();
                query_sandbox += $"\r\n{query}";
                SQLiteCommand cmd_init = new SQLiteCommand(query, conn);
                cmd_init.ExecuteNonQuery();

                for (int i = 0; i < fields_lst.Count; i++)
                {
                    query_init_data += $"@colunm_{i},";
                }
                query_init_data = query_init_data.Trim(',');
                query_init_data += ");";
                SQLiteCommand cmd_add = new SQLiteCommand(query_init_data, conn);
                for (int i = 0; i < fields_lst.Count; i++)
                {
                    cmd_add.Parameters.Add(new SQLiteParameter($"@colunm_{i}", fields_lst[i]));
                }

                

                //cmd.Parameters.Add(new SQLiteParameter("@Image", buffer));
                //cmd.CommandText = $"INSERT INTO Decks (Image) VALUES (@Image);";
                query_sandbox += $"\r\n{query_init_data}";
                cmd_add.ExecuteNonQuery();
            }
        }
    }
}
