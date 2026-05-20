namespace _4915ui
{
	partial class AddOrderForm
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
			this.lblOrderID = new System.Windows.Forms.Label();
			this.txtOrderID = new System.Windows.Forms.TextBox();
			this.lblSalesID = new System.Windows.Forms.Label();
			this.cboSalesID = new System.Windows.Forms.ComboBox();
			this.lblStartDate = new System.Windows.Forms.Label();
			this.lblEndDate = new System.Windows.Forms.Label();
			this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnCancel1 = new System.Windows.Forms.Button();
			this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
			this.SuspendLayout();
			// 
			// lblOrderID
			// 
			this.lblOrderID.AutoSize = true;
			this.lblOrderID.Location = new System.Drawing.Point(60, 71);
			this.lblOrderID.Name = "lblOrderID";
			this.lblOrderID.Size = new System.Drawing.Size(129, 15);
			this.lblOrderID.TabIndex = 0;
			this.lblOrderID.Text = "Production Order ID:";
			// 
			// txtOrderID
			// 
			this.txtOrderID.Location = new System.Drawing.Point(206, 68);
			this.txtOrderID.Name = "txtOrderID";
			this.txtOrderID.Size = new System.Drawing.Size(121, 25);
			this.txtOrderID.TabIndex = 1;
			this.txtOrderID.TextChanged += new System.EventHandler(this.txtOrderID_TextChanged);
			// 
			// lblSalesID
			// 
			this.lblSalesID.AutoSize = true;
			this.lblSalesID.Location = new System.Drawing.Point(413, 71);
			this.lblSalesID.Name = "lblSalesID";
			this.lblSalesID.Size = new System.Drawing.Size(96, 15);
			this.lblSalesID.TabIndex = 2;
			this.lblSalesID.Text = "Sales Order ID:";
			// 
			// cboSalesID
			// 
			this.cboSalesID.FormattingEnabled = true;
			this.cboSalesID.Location = new System.Drawing.Point(538, 71);
			this.cboSalesID.Name = "cboSalesID";
			this.cboSalesID.Size = new System.Drawing.Size(121, 23);
			this.cboSalesID.TabIndex = 3;
			this.cboSalesID.SelectedIndexChanged += new System.EventHandler(this.cboSalesID_SelectedIndexChanged);
			// 
			// lblStartDate
			// 
			this.lblStartDate.AutoSize = true;
			this.lblStartDate.Location = new System.Drawing.Point(60, 157);
			this.lblStartDate.Name = "lblStartDate";
			this.lblStartDate.Size = new System.Drawing.Size(68, 15);
			this.lblStartDate.TabIndex = 4;
			this.lblStartDate.Text = "Start Date:";
			// 
			// lblEndDate
			// 
			this.lblEndDate.AutoSize = true;
			this.lblEndDate.Location = new System.Drawing.Point(413, 164);
			this.lblEndDate.Name = "lblEndDate";
			this.lblEndDate.Size = new System.Drawing.Size(64, 15);
			this.lblEndDate.TabIndex = 5;
			this.lblEndDate.Text = "End Date:";
			// 
			// dtpStartDate
			// 
			this.dtpStartDate.Location = new System.Drawing.Point(150, 157);
			this.dtpStartDate.Name = "dtpStartDate";
			this.dtpStartDate.Size = new System.Drawing.Size(200, 25);
			this.dtpStartDate.TabIndex = 7;
			this.dtpStartDate.ValueChanged += new System.EventHandler(this.dtpStartDate_ValueChanged);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(575, 447);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(93, 23);
			this.btnAdd.TabIndex = 9;
			this.btnAdd.Text = "Add Record";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// btnCancel1
			// 
			this.btnCancel1.Location = new System.Drawing.Point(710, 447);
			this.btnCancel1.Name = "btnCancel1";
			this.btnCancel1.Size = new System.Drawing.Size(75, 23);
			this.btnCancel1.TabIndex = 10;
			this.btnCancel1.Text = "Cancel";
			this.btnCancel1.UseVisualStyleBackColor = true;
			// 
			// dtpEndDate
			// 
			this.dtpEndDate.Location = new System.Drawing.Point(505, 157);
			this.dtpEndDate.Name = "dtpEndDate";
			this.dtpEndDate.Size = new System.Drawing.Size(200, 25);
			this.dtpEndDate.TabIndex = 11;
			this.dtpEndDate.ValueChanged += new System.EventHandler(this.dtpEndDate_ValueChanged);
			// 
			// AddOrderForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(864, 531);
			this.Controls.Add(this.dtpEndDate);
			this.Controls.Add(this.btnCancel1);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.dtpStartDate);
			this.Controls.Add(this.lblEndDate);
			this.Controls.Add(this.lblStartDate);
			this.Controls.Add(this.cboSalesID);
			this.Controls.Add(this.lblSalesID);
			this.Controls.Add(this.txtOrderID);
			this.Controls.Add(this.lblOrderID);
			this.Name = "AddOrderForm";
			this.Text = "AddOrderForm";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblOrderID;
		private System.Windows.Forms.TextBox txtOrderID;
		private System.Windows.Forms.Label lblSalesID;
		private System.Windows.Forms.ComboBox cboSalesID;
		private System.Windows.Forms.Label lblStartDate;
		private System.Windows.Forms.Label lblEndDate;
		private System.Windows.Forms.DateTimePicker dtpStartDate;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnCancel1;
		private System.Windows.Forms.DateTimePicker dtpEndDate;
	}
}