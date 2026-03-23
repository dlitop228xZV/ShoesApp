using System.Drawing;
using System.Windows.Forms;

namespace ShoesApp
{
    partial class ProductControl
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox ProductPicture;
        private Label categoryLabel;
        private Label descriptionLabel;
        private Label priceLabel;
        private Label finalPriceLabel;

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
            this.categoryLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.typeLabel = new System.Windows.Forms.Label();
            this.producerLabel = new System.Windows.Forms.Label();
            this.providerLabel = new System.Windows.Forms.Label();
            this.countLabel = new System.Windows.Forms.Label();
            this.discountLabel = new System.Windows.Forms.Label();
            this.finalPriceLabel = new System.Windows.Forms.Label();
            this.ProductPicture = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ProductPicture)).BeginInit();
            this.SuspendLayout();
            // 
            // categoryLabel
            // 
            this.categoryLabel.AutoSize = true;
            this.categoryLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.categoryLabel.Location = new System.Drawing.Point(166, 10);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(84, 20);
            this.categoryLabel.TabIndex = 1;
            this.categoryLabel.Text = "Категория";
            this.categoryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.descriptionLabel.ForeColor = System.Drawing.Color.Black;
            this.descriptionLabel.Location = new System.Drawing.Point(167, 45);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(264, 29);
            this.descriptionLabel.TabIndex = 2;
            this.descriptionLabel.Text = "Описание товара";
            // 
            // priceLabel
            // 
            this.priceLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.priceLabel.ForeColor = System.Drawing.Color.MediumSpringGreen;
            this.priceLabel.Location = new System.Drawing.Point(166, 112);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(90, 25);
            this.priceLabel.TabIndex = 3;
            this.priceLabel.Text = "0 ₽";
            this.priceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // typeLabel
            // 
            this.typeLabel.AutoSize = true;
            this.typeLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.typeLabel.Location = new System.Drawing.Point(313, 10);
            this.typeLabel.Name = "typeLabel";
            this.typeLabel.Size = new System.Drawing.Size(118, 20);
            this.typeLabel.TabIndex = 1;
            this.typeLabel.Text = "Наименование";
            this.typeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // producerLabel
            // 
            this.producerLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.producerLabel.ForeColor = System.Drawing.Color.Black;
            this.producerLabel.Location = new System.Drawing.Point(167, 74);
            this.producerLabel.Name = "producerLabel";
            this.producerLabel.Size = new System.Drawing.Size(264, 19);
            this.producerLabel.TabIndex = 2;
            this.producerLabel.Text = "Производитель:";
            // 
            // providerLabel
            // 
            this.providerLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.providerLabel.ForeColor = System.Drawing.Color.Black;
            this.providerLabel.Location = new System.Drawing.Point(167, 93);
            this.providerLabel.Name = "providerLabel";
            this.providerLabel.Size = new System.Drawing.Size(264, 19);
            this.providerLabel.TabIndex = 2;
            this.providerLabel.Text = "Поставщик:";
            // 
            // countLabel
            // 
            this.countLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.countLabel.ForeColor = System.Drawing.Color.Black;
            this.countLabel.Location = new System.Drawing.Point(166, 137);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(99, 19);
            this.countLabel.TabIndex = 2;
            this.countLabel.Text = "Количество: шт.";
            // 
            // discountLabel
            // 
            this.discountLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.discountLabel.ForeColor = System.Drawing.Color.MediumSpringGreen;
            this.discountLabel.Location = new System.Drawing.Point(351, 112);
            this.discountLabel.Name = "discountLabel";
            this.discountLabel.Size = new System.Drawing.Size(80, 25);
            this.discountLabel.TabIndex = 3;
            this.discountLabel.Text = "-0 %";
            this.discountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // finalPriceLabel
            // 
            this.finalPriceLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.finalPriceLabel.ForeColor = System.Drawing.Color.Black;
            this.finalPriceLabel.Location = new System.Drawing.Point(256, 112);
            this.finalPriceLabel.Name = "finalPriceLabel";
            this.finalPriceLabel.Size = new System.Drawing.Size(90, 25);
            this.finalPriceLabel.TabIndex = 4;
            this.finalPriceLabel.Text = "0 ₽";
            this.finalPriceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.finalPriceLabel.Visible = false;
            // 
            // ProductPicture
            // 
            this.ProductPicture.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ProductPicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductPicture.Location = new System.Drawing.Point(10, 10);
            this.ProductPicture.Name = "ProductPicture";
            this.ProductPicture.Size = new System.Drawing.Size(150, 150);
            this.ProductPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ProductPicture.TabIndex = 0;
            this.ProductPicture.TabStop = false;
            this.ProductPicture.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxLogo_Paint);
            // 
            // ProductControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.finalPriceLabel);
            this.Controls.Add(this.discountLabel);
            this.Controls.Add(this.priceLabel);
            this.Controls.Add(this.countLabel);
            this.Controls.Add(this.providerLabel);
            this.Controls.Add(this.producerLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.typeLabel);
            this.Controls.Add(this.categoryLabel);
            this.Controls.Add(this.ProductPicture);
            this.Name = "ProductControl";
            this.Size = new System.Drawing.Size(450, 175);
            ((System.ComponentModel.ISupportInitialize)(this.ProductPicture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void pictureBoxLogo_Paint(object sender, PaintEventArgs e)
        {
            if (ProductPicture.Image == null)
            {
                e.Graphics.DrawString("Нет изображения",
                    new Font("Segoe UI", 10),
                    Brushes.Gray,
                    new PointF(30, 60));
            }
        }

        private Label typeLabel;
        private Label producerLabel;
        private Label providerLabel;
        private Label countLabel;
        private Label discountLabel;
    }
}