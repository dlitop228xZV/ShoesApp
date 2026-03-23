using System.Drawing;
using System.Windows.Forms;
using System;

namespace ShoesApp
{
    partial class OrderControl
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblCode;
        private Label lblStatus;
        private Label lblAddress;
        private Label lblOrderDate;
        private Label lblDeliveryDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCode = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCode
            // 
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCode.Location = new System.Drawing.Point(3, 12);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(280, 25);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "Заказ #";
            this.lblCode.Click += new System.EventHandler(this.Control_Click);
            this.lblCode.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Control_MouseDoubleClick);
            this.lblCode.MouseEnter += new System.EventHandler(this.Control_MouseEnter);
            this.lblCode.MouseLeave += new System.EventHandler(this.Control_MouseLeave);
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.Location = new System.Drawing.Point(4, 37);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(280, 20);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Статус:";
            this.lblStatus.Click += new System.EventHandler(this.Control_Click);
            this.lblStatus.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Control_MouseDoubleClick);
            this.lblStatus.MouseEnter += new System.EventHandler(this.Control_MouseEnter);
            this.lblStatus.MouseLeave += new System.EventHandler(this.Control_MouseLeave);
            // 
            // lblAddress
            // 
            this.lblAddress.Location = new System.Drawing.Point(3, 57);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(294, 23);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Адрес: ";
            this.lblAddress.Click += new System.EventHandler(this.Control_Click);
            this.lblAddress.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Control_MouseDoubleClick);
            this.lblAddress.MouseEnter += new System.EventHandler(this.Control_MouseEnter);
            this.lblAddress.MouseLeave += new System.EventHandler(this.Control_MouseLeave);
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrderDate.Location = new System.Drawing.Point(4, 80);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(140, 20);
            this.lblOrderDate.TabIndex = 2;
            this.lblOrderDate.Text = "Дата заказа:";
            this.lblOrderDate.Click += new System.EventHandler(this.Control_Click);
            this.lblOrderDate.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Control_MouseDoubleClick);
            this.lblOrderDate.MouseEnter += new System.EventHandler(this.Control_MouseEnter);
            this.lblOrderDate.MouseLeave += new System.EventHandler(this.Control_MouseLeave);
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeliveryDate.Location = new System.Drawing.Point(160, 80);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(140, 20);
            this.lblDeliveryDate.TabIndex = 3;
            this.lblDeliveryDate.Text = "Доставка:";
            this.lblDeliveryDate.Click += new System.EventHandler(this.Control_Click);
            this.lblDeliveryDate.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Control_MouseDoubleClick);
            this.lblDeliveryDate.MouseEnter += new System.EventHandler(this.Control_MouseEnter);
            this.lblDeliveryDate.MouseLeave += new System.EventHandler(this.Control_MouseLeave);
            // 
            // OrderControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblOrderDate);
            this.Controls.Add(this.lblDeliveryDate);
            this.Name = "OrderControl";
            this.Size = new System.Drawing.Size(300, 110);
            this.Click += new System.EventHandler(this.Control_Click);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.Control_MouseDoubleClick);
            this.MouseEnter += new System.EventHandler(this.Control_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.Control_MouseLeave);
            this.ResumeLayout(false);
        }
    }
}