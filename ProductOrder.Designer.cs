namespace _4915ui
{
    partial class ProductOrder
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.lblSearch = new System.Windows.Forms.Label();
			this.btnAddOrder = new System.Windows.Forms.Button();
			this.btnViewDetails = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.ProductOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.SalesOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.StartDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.EndDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();
			// 
			// lblSearch
			// 
			this.lblSearch.AutoSize = true;
			this.lblSearch.Location = new System.Drawing.Point(63, 52);
			this.lblSearch.Name = "lblSearch";
			this.lblSearch.Size = new System.Drawing.Size(119, 15);
			this.lblSearch.TabIndex = 0;
			this.lblSearch.Text = "Enter SalesOrderID";
			this.lblSearch.Click += new System.EventHandler(this.label1_Click);
			// 
			// btnAddOrder
			// 
			this.btnAddOrder.Location = new System.Drawing.Point(478, 52);
			this.btnAddOrder.Name = "btnAddOrder";
			this.btnAddOrder.Size = new System.Drawing.Size(97, 23);
			this.btnAddOrder.TabIndex = 2;
			this.btnAddOrder.Text = "AddOrder";
			this.btnAddOrder.UseVisualStyleBackColor = true;
			this.btnAddOrder.Click += new System.EventHandler(this.btnAddOrder_Click);
			// 
			// btnViewDetails
			// 
			this.btnViewDetails.Location = new System.Drawing.Point(627, 52);
			this.btnViewDetails.Name = "btnViewDetails";
			this.btnViewDetails.Size = new System.Drawing.Size(119, 23);
			this.btnViewDetails.TabIndex = 3;
			this.btnViewDetails.Text = "ViewDetails";
			this.btnViewDetails.UseVisualStyleBackColor = true;
			this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProductOrderID,
            this.SalesOrderID,
            this.StartDate,
            this.EndDate,
            this.Status});
			this.dataGridView1.Location = new System.Drawing.Point(66, 97);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersWidth = 51;
			this.dataGridView1.RowTemplate.Height = 27;
			this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dataGridView1.Size = new System.Drawing.Size(680, 341);
			this.dataGridView1.TabIndex = 4;
			this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(201, 50);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(100, 25);
			this.txtSearch.TabIndex = 5;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// ProductOrderID
			// 
			this.ProductOrderID.HeaderText = "ProductOrderID";
			this.ProductOrderID.MinimumWidth = 6;
			this.ProductOrderID.Name = "ProductOrderID";
			this.ProductOrderID.Width = 125;
			// 
			// SalesOrderID
			// 
			this.SalesOrderID.HeaderText = "SalesOrderID";
			this.SalesOrderID.MinimumWidth = 6;
			this.SalesOrderID.Name = "SalesOrderID";
			this.SalesOrderID.Width = 125;
			// 
			// StartDate
			// 
			this.StartDate.HeaderText = "StartDate";
			this.StartDate.MinimumWidth = 6;
			this.StartDate.Name = "StartDate";
			this.StartDate.Width = 125;
			// 
			// EndDate
			// 
			this.EndDate.HeaderText = "EndDate";
			this.EndDate.MinimumWidth = 6;
			this.EndDate.Name = "EndDate";
			this.EndDate.Width = 125;
			// 
			// Status
			// 
			this.Status.HeaderText = "Status";
			this.Status.MinimumWidth = 6;
			this.Status.Name = "Status";
			this.Status.Width = 125;
			// 
			// ProductOrder
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.txtSearch);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.btnViewDetails);
			this.Controls.Add(this.btnAddOrder);
			this.Controls.Add(this.lblSearch);
			this.Name = "ProductOrder";
			this.Text = "ProductOrder";
			this.Load += new System.EventHandler(this.Form1_Load);
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

		#endregion

		private System.Windows.Forms.Label lblSearch;
		private System.Windows.Forms.Button btnAddOrder;
		private System.Windows.Forms.Button btnViewDetails;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.ComponentModel.BackgroundWorker backgroundWorker1;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.DataGridViewTextBoxColumn ProductOrderID;
		private System.Windows.Forms.DataGridViewTextBoxColumn SalesOrderID;
		private System.Windows.Forms.DataGridViewTextBoxColumn StartDate;
		private System.Windows.Forms.DataGridViewTextBoxColumn EndDate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Status;
	}
}

