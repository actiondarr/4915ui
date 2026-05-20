using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4915ui
{
	// Model 层：对应数据库中的 ProductOrder 表
	public class ProductOrderModel
	{
		public string ProductOrderID { get; set; }
		public string SalesOrderID { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Status { get; set; }
	}
}
