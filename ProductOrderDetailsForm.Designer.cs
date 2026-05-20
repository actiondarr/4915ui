namespace _4915ui
{
	partial class ProductOrderDetailsForm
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
			this.txtOrderID = new System.Windows.Forms.TextBox();
			this.cboSalesID = new System.Windows.Forms.ComboBox();
			this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
			this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
			this.btnEdit = new System.Windows.Forms.Button();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.cboStatus = new System.Windows.Forms.ComboBox();
			this.lblOrderID = new System.Windows.Forms.Label();
			this.lblSalesID = new System.Windows.Forms.Label();
			this.lblStatus = new System.Windows.Forms.Label();
			this.lblStartDate = new System.Windows.Forms.Label();
			this.lblEndDate = new System.Windows.Forms.Label();
			this.dgvMaterials = new System.Windows.Forms.DataGridView();
			this.lblGridTitle = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).BeginInit();
			this.SuspendLayout();
			// 
			// txtOrderID
			// 
			this.txtOrderID.Enabled = false;
			this.txtOrderID.Location = new System.Drawing.Point(160, 39);
			this.txtOrderID.Name = "txtOrderID";
			this.txtOrderID.Size = new System.Drawing.Size(116, 25);
			this.txtOrderID.TabIndex = 0;
			// 
			// cboSalesID
			// 
			this.cboSalesID.Enabled = false;
			this.cboSalesID.FormattingEnabled = true;
			this.cboSalesID.Location = new System.Drawing.Point(160, 87);
			this.cboSalesID.Name = "cboSalesID";
			this.cboSalesID.Size = new System.Drawing.Size(121, 23);
			this.cboSalesID.TabIndex = 1;
			// 
			// dtpStartDate
			// 
			this.dtpStartDate.Enabled = false;
			this.dtpStartDate.Location = new System.Drawing.Point(150, 197);
			this.dtpStartDate.Name = "dtpStartDate";
			this.dtpStartDate.Size = new System.Drawing.Size(200, 25);
			this.dtpStartDate.TabIndex = 2;
			// 
			// dtpEndDate
			// 
			this.dtpEndDate.Enabled = false;
			this.dtpEndDate.Location = new System.Drawing.Point(150, 256);
			this.dtpEndDate.Name = "dtpEndDate";
			this.dtpEndDate.Size = new System.Drawing.Size(200, 25);
			this.dtpEndDate.TabIndex = 3;
			// 
			// btnEdit
			// 
			this.btnEdit.Location = new System.Drawing.Point(111, 313);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(135, 39);
			this.btnEdit.TabIndex = 4;
			this.btnEdit.Text = "Edit Record";
			this.btnEdit.UseVisualStyleBackColor = true;
			// 
			// btnSave
			// 
			this.btnSave.Location = new System.Drawing.Point(29, 399);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(108, 23);
			this.btnSave.TabIndex = 5;
			this.btnSave.Text = "Save Changes";
			this.btnSave.UseVisualStyleBackColor = true;
			this.btnSave.Visible = false;
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(507, 399);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(88, 23);
			this.btnCancel.TabIndex = 6;
			this.btnCancel.Text = "Cancel Edit";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Visible = false;
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(665, 399);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(95, 23);
			this.btnDelete.TabIndex = 7;
			this.btnDelete.Text = "Delete Order";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Visible = false;
			// 
			// cboStatus
			// 
			this.cboStatus.Enabled = false;
			this.cboStatus.FormattingEnabled = true;
			this.cboStatus.Location = new System.Drawing.Point(160, 133);
			this.cboStatus.Name = "cboStatus";
			this.cboStatus.Size = new System.Drawing.Size(121, 23);
			this.cboStatus.TabIndex = 8;
			// 
			// lblOrderID
			// 
			this.lblOrderID.AutoSize = true;
			this.lblOrderID.Location = new System.Drawing.Point(12, 42);
			this.lblOrderID.Name = "lblOrderID";
			this.lblOrderID.Size = new System.Drawing.Size(125, 15);
			this.lblOrderID.TabIndex = 9;
			this.lblOrderID.Text = "Production Order ID";
			this.lblOrderID.Click += new System.EventHandler(this.label1_Click);
			// 
			// lblSalesID
			// 
			this.lblSalesID.AutoSize = true;
			this.lblSalesID.Location = new System.Drawing.Point(12, 90);
			this.lblSalesID.Name = "lblSalesID";
			this.lblSalesID.Size = new System.Drawing.Size(92, 15);
			this.lblSalesID.TabIndex = 10;
			this.lblSalesID.Text = "Sales Order ID";
			// 
			// lblStatus
			// 
			this.lblStatus.AutoSize = true;
			this.lblStatus.Location = new System.Drawing.Point(12, 136);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(78, 15);
			this.lblStatus.TabIndex = 11;
			this.lblStatus.Text = "Order Status";
			// 
			// lblStartDate
			// 
			this.lblStartDate.AutoSize = true;
			this.lblStartDate.Location = new System.Drawing.Point(15, 197);
			this.lblStartDate.Name = "lblStartDate";
			this.lblStartDate.Size = new System.Drawing.Size(60, 15);
			this.lblStartDate.TabIndex = 12;
			this.lblStartDate.Text = "StartDate";
			// 
			// lblEndDate
			// 
			this.lblEndDate.AutoSize = true;
			this.lblEndDate.Location = new System.Drawing.Point(15, 256);
			this.lblEndDate.Name = "lblEndDate";
			this.lblEndDate.Size = new System.Drawing.Size(60, 15);
			this.lblEndDate.TabIndex = 13;
			this.lblEndDate.Text = "End Date";
			// 
			// dgvMaterials
			// 
			this.dgvMaterials.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvMaterials.Location = new System.Drawing.Point(377, 64);
			this.dgvMaterials.Name = "dgvMaterials";
			this.dgvMaterials.RowHeadersWidth = 51;
			this.dgvMaterials.RowTemplate.Height = 27;
			this.dgvMaterials.Size = new System.Drawing.Size(411, 313);
			this.dgvMaterials.TabIndex = 14;
			// 
			// lblGridTitle
			// 
			this.lblGridTitle.AutoSize = true;
			this.lblGridTitle.Location = new System.Drawing.Point(504, 39);
			this.lblGridTitle.Name = "lblGridTitle";
			this.lblGridTitle.Size = new System.Drawing.Size(162, 15);
			this.lblGridTitle.TabIndex = 15;
			this.lblGridTitle.Text = "Material Requirements List";
			// 
			// ProductOrderDetailsForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.lblGridTitle);
			this.Controls.Add(this.dgvMaterials);
			this.Controls.Add(this.lblEndDate);
			this.Controls.Add(this.lblStartDate);
			this.Controls.Add(this.lblStatus);
			this.Controls.Add(this.lblSalesID);
			this.Controls.Add(this.lblOrderID);
			this.Controls.Add(this.cboStatus);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.btnSave);
			this.Controls.Add(this.btnEdit);
			this.Controls.Add(this.dtpEndDate);
			this.Controls.Add(this.dtpStartDate);
			this.Controls.Add(this.cboSalesID);
			this.Controls.Add(this.txtOrderID);
			this.Name = "ProductOrderDetailsForm";
			this.Text = "ProductOrderDetailsForm";
			this.Load += new System.EventHandler(this.PODetail_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtOrderID;
		private System.Windows.Forms.ComboBox cboSalesID;
		private System.Windows.Forms.DateTimePicker dtpStartDate;
		private System.Windows.Forms.DateTimePicker dtpEndDate;
		private System.Windows.Forms.Button btnEdit;
		private System.Windows.Forms.Button btnSave;
		private System.Windows.Forms.Button btnCancel;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.ComboBox cboStatus;
		private System.Windows.Forms.Label lblOrderID;
		private System.Windows.Forms.Label lblSalesID;
		private System.Windows.Forms.Label lblStatus;
		private System.Windows.Forms.Label lblStartDate;
		private System.Windows.Forms.Label lblEndDate;
		private System.Windows.Forms.DataGridView dgvMaterials;
		private System.Windows.Forms.Label lblGridTitle;
	}
}