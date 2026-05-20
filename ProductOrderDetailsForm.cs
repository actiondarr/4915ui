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
	public partial class ProductOrderDetailsForm : Form
	{
		private string currentOrderID;
		public ProductOrderDetailsForm(string orderID)
		{
			InitializeComponent();
			currentOrderID = orderID;
		}

		private void PODetail_Load(object sender, EventArgs e)
		{

		}

		private void label1_Click(object sender, EventArgs e)
		{

		}
	}
}
