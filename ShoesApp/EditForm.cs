using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ShoesApp
{
    public partial class EditForm : Form
    {
        private readonly ShoesDataClassesDataContext dbContext;
        private readonly Products sourceProduct;
        private readonly bool isNewProduct;
        private string currentImagePath;

        public EditForm(Products productToEdit, ShoesDataClassesDataContext context)
        {
            InitializeComponent();
            dbContext = context;
            sourceProduct = productToEdit;
            isNewProduct = productToEdit == null;
            Text = isNewProduct ? "Добавление нового товара" : "Редактирование товара";
            LoadComboBoxes();
            if (!isNewProduct)
                LoadProductData();
            cmbType.Enabled = false;
            cmbType.Text = "Не используется";
        }

        private void LoadComboBoxes()
        {
            try
            {
                cmbCategory.DataSource = dbContext.Categories.OrderBy(x => x.CategoryName).ToList();
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";

                cmbProducer.DataSource = dbContext.Manufacturers.OrderBy(x => x.ManufacturerName).ToList();
                cmbProducer.DisplayMember = "ManufacturerName";
                cmbProducer.ValueMember = "ManufacturerID";

                cmbProvider.DataSource = dbContext.Suppliers.OrderBy(x => x.SupplierName).ToList();
                cmbProvider.DisplayMember = "SupplierName";
                cmbProvider.ValueMember = "SupplierID";

                cmbType.DataSource = new[] { "Не используется" };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadProductData()
        {
            txtArticle.Text = sourceProduct.ArticleNumber;
            priceMTB.Text = sourceProduct.Price.ToString();
            discountMTB.Text = (sourceProduct.DiscountPercent ?? 0m).ToString("N0");
            countMTB.Text = sourceProduct.StockQuantity.ToString();
            txtDescription.Text = sourceProduct.Description ?? sourceProduct.ProductName ?? string.Empty;
            cmbCategory.SelectedValue = sourceProduct.CategoryID;
            cmbProducer.SelectedValue = sourceProduct.ManufacturerID;
            cmbProvider.SelectedValue = sourceProduct.SupplierID;
            LoadProductImage(sourceProduct.PhotoPath);
        }

        private void LoadProductImage(string path)
        {
            try
            {
                currentImagePath = path;
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                    using (var image = Image.FromStream(stream))
                    {
                        pictureBoxProduct.Image = new Bitmap(image);
                    }
                }
                else
                {
                    pictureBoxProduct.Image = null;
                }
            }
            catch
            {
                pictureBoxProduct.Image = null;
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Выберите изображение товара";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = openFileDialog.FileName;
                    LoadProductImage(currentImagePath);
                }
            }
        }

        private void btnClearImage_Click(object sender, EventArgs e)
        {
            currentImagePath = null;
            pictureBoxProduct.Image = null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                var product = sourceProduct;
                if (product == null)
                {
                    product = new Products();
                    dbContext.Products.InsertOnSubmit(product);
                }

                product.ArticleNumber = txtArticle.Text.Trim();
                product.ProductName = txtArticle.Text.Trim();
                product.Unit = "шт.";
                product.Price = decimal.Parse(priceMTB.Text);
                product.DiscountPercent = ParseDecimalOrZero(discountMTB.Text);
                product.StockQuantity = int.Parse(countMTB.Text);
                product.Description = txtDescription.Text.Trim();
                product.CategoryID = (int)cmbCategory.SelectedValue;
                product.ManufacturerID = (int)cmbProducer.SelectedValue;
                product.SupplierID = (int)cmbProvider.SelectedValue;
                product.PhotoPath = currentImagePath;

                dbContext.SubmitChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal ParseDecimalOrZero(string text)
        {
            decimal value;
            return decimal.TryParse(text, out value) ? value : 0m;
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул товара!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtArticle.Focus();
                return false;
            }

            if (!decimal.TryParse(priceMTB.Text, out var price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                priceMTB.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(discountMTB.Text) &&
                (!decimal.TryParse(discountMTB.Text, out var discount) || discount < 0 || discount > 100))
            {
                MessageBox.Show("Скидка должна быть от 0 до 100!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                discountMTB.Focus();
                return false;
            }

            if (!int.TryParse(countMTB.Text, out var count) || count < 0)
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                countMTB.Focus();
                return false;
            }

            if (cmbCategory.SelectedItem == null || cmbProducer.SelectedItem == null || cmbProvider.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию, производителя и поставщика!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
