using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4915ui
{
	using System.Data.SqlClient;
	using MySql.Data.MySqlClient;

	public static class DBConnection
	{
		public static string host = "127.0.0.1";
		public static string db = "premium_living"; // 你的数据库名
		public static string userId = "root";
		public static string password = ""; // 你的数据库密码

		public static MySqlConnection GetConnection()
		{
			string connStr = $"Server={host}; Database={db}; User ID={userId}; Password={password}; Pooling=true;";
			return new MySqlConnection(connStr);
		}
	}
}
