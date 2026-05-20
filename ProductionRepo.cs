using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient; // 引入 MySQL 库

namespace _4915ui
{
	public class ProductionRepo
	{
		// 获取所有生产订单的方法
		public List<ProductOrderModel> GetAllOrders()
		{
			List<ProductOrderModel> orderList = new List<ProductOrderModel>();

			// 1. 调用你写好的 DBConnection 获取连接
			using (MySqlConnection conn = DBConnection.GetConnection())
			{
				// 2. 准备 SQL 查询语句 (确保表名是 ProductOrder)
				string sql = "SELECT ProductOrderID, SalesOrderID, StartDate, EndDate, Status FROM ProductOrder";

				using (MySqlCommand cmd = new MySqlCommand(sql, conn))
				{
					try
					{
						conn.Open(); // 打开数据库连接
						using (MySqlDataReader reader = cmd.ExecuteReader())
						{
							// 3. 逐行读取 MySQL 里的数据
							while (reader.Read())
							{
								ProductOrderModel order = new ProductOrderModel();
								order.ProductOrderID = reader["ProductOrderID"].ToString();
								order.SalesOrderID = reader["SalesOrderID"].ToString();
								order.StartDate = Convert.ToDateTime(reader["StartDate"]);
								order.EndDate = Convert.ToDateTime(reader["EndDate"]);
								order.Status = reader["Status"].ToString();

								// 把这一行数据加到列表中
								orderList.Add(order);
							}
						}
					}
					catch (Exception ex)
					{
						System.Windows.Forms.MessageBox.Show("数据库加载错误: " + ex.Message, "Error");
					}
				}
			}
			return orderList; // 返回装满数据的列表
		}
	}
}