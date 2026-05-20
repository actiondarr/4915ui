using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4915ui
{
    public partial class ProductOrder : Form
    {
        public ProductOrder()
        {
            InitializeComponent();
        }

		private void Form1_Load(object sender, EventArgs e)
		{
			// 1. 阻止表格自动生成多余的列 (非常重要，否则列会重复)
			dataGridView1.AutoGenerateColumns = false;

			// 2. 将你画好的列和 Model 里的属性名进行绑定
			dataGridView1.Columns["ProductOrderID"].DataPropertyName = "ProductOrderID";
			dataGridView1.Columns["SalesOrderID"].DataPropertyName = "SalesOrderID";
			dataGridView1.Columns["StartDate"].DataPropertyName = "StartDate";
			dataGridView1.Columns["EndDate"].DataPropertyName = "EndDate";
			dataGridView1.Columns["Status"].DataPropertyName = "Status";

			// 3. 调用 Repository 获取数据
			ProductionRepo repo = new ProductionRepo();
			List<ProductOrderModel> orders = repo.GetAllOrders();

			// 4. 将数据源绑定到表格
			dataGridView1.DataSource = orders;
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}



		private void btnAddOrder_Click(object sender, EventArgs e)
		{
			AddOrderForm addForm = new AddOrderForm();
			addForm.ShowDialog();
		}


		private void txtSearch_TextChanged(object sender, EventArgs e)
		{

		}

		private void btnViewDetails_Click(object sender, EventArgs e)
		{
			// 1. 检查用户是否在表格中选中了行
			if (dataGridView1.SelectedRows.Count > 0)
			{
				// 2. 从选中行中提取 ID (假设你的 ProductOrderID 在第一列，即索引 0)
				string selectedID = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

				// 3. 将 ID 传递给详情窗体并显示
				ProductOrderDetailsForm viewDetail = new ProductOrderDetailsForm(selectedID);
				viewDetail.ShowDialog();
			}
			else
			{
				// 如果没选中任何行，提醒用户
				MessageBox.Show("  .", "Information");
			}

		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}
	}
}
