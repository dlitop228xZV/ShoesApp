using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ShoesApp
{
    public partial class ProductControl : UserControl
    {
        private readonly Products product;
        private readonly ShoesDataClassesDataContext dbContext;

        public event EventHandler<ProductControl> ProductClicked;
        public event EventHandler<ProductControl> ProductDoubleClicked;

        [Browsable(false)]
        public bool IsSelected { get; private set; }

        [Browsable(false)]
        public Products Product => product;

        public ProductControl(Products product, ShoesDataClassesDataContext context)
        {
            InitializeComponent();
            this.product = product;
            dbContext = context;
            InitializeEvents();
            UpdateProductInfo();
        }

        private void InitializeEvents()
        {
            foreach (Control control in Controls)
            {
                control.Click += Control_Click;
                control.MouseEnter += Control_MouseEnter;
                control.MouseLeave += Control_MouseLeave;
                control.MouseDoubleClick += Control_MouseDoubleClick;
            }

            Click += Control_Click;
            MouseEnter += Control_MouseEnter;
            MouseLeave += Control_MouseLeave;
            MouseDoubleClick += Control_MouseDoubleClick;
        }

        private void Control_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ProductDoubleClicked?.Invoke(this, this);
        }

        private void Control_Click(object sender, EventArgs e)
        {
            if (e is MouseEventArgs me && me.Clicks > 1)
                return;

            SetSelected(true);
            ProductClicked?.Invoke(this, this);
        }

        private void Control_MouseEnter(object sender, EventArgs e)
        {
            if (!IsSelected)
            {
                ApplyBackground(true);
                Cursor = Cursors.Hand;
            }
        }

        private void Control_MouseLeave(object sender, EventArgs e)
        {
            if (!IsSelected)
            {
                UpdateProductInfo();
                Cursor = Cursors.Default;
            }
        }

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            if (selected)
            {
                BackColor = Color.FromArgb(230, 240, 255);
                BorderStyle = BorderStyle.Fixed3D;
                Cursor = Cursors.Default;
                SetTextColors(Color.Black);
            }
            else
            {
                UpdateProductInfo();
            }
        }

        private void UpdateProductInfo()
        {
            var category = product.Categories;
            var manufacturer = product.Manufacturers;
            var supplier = product.Suppliers;
            var discount = product.DiscountPercent ?? 0m;
            var finalPrice = product.Price * (100m - discount) / 100m;

            categoryLabel.Text = category?.CategoryName ?? "Без категории";
            producerLabel.Text = $"Производитель: {manufacturer?.ManufacturerName ?? "Не указан"}";
            descriptionLabel.Text = string.IsNullOrWhiteSpace(product.ProductName)
                ? (product.Description ?? string.Empty)
                : product.ProductName;
            providerLabel.Text = $"Поставщик: {supplier?.SupplierName ?? "Не указан"}";
            countLabel.Text = $"Количество: {product.StockQuantity} шт.";
            discountLabel.Text = $"{discount:N0}%";
            typeLabel.Text = product.Unit ?? "шт.";

            if (discount > 0)
            {
                priceLabel.Font = new Font(priceLabel.Font, FontStyle.Strikeout);
                priceLabel.ForeColor = Color.Red;
                priceLabel.Text = product.Price.ToString("N2") + " ₽";
                finalPriceLabel.Text = finalPrice.ToString("N2") + " ₽";
                finalPriceLabel.Visible = true;
            }
            else
            {
                priceLabel.Font = new Font(priceLabel.Font, FontStyle.Regular);
                priceLabel.ForeColor = Color.MediumSpringGreen;
                priceLabel.Text = product.Price.ToString("N2") + " ₽";
                finalPriceLabel.Visible = false;
            }

            ApplyBackground(false);
            LoadProductImage();
        }

        private void ApplyBackground(bool hover)
        {
            var discount = product.DiscountPercent ?? 0m;
            if (product.StockQuantity == 0)
            {
                BackColor = hover ? Color.FromArgb(193, 236, 250) : Color.FromArgb(173, 216, 230);
                SetTextColors(Color.Black);
            }
            else if (discount > 15m)
            {
                BackColor = hover ? Color.FromArgb(62, 149, 95) : Color.FromArgb(0x2E, 0x8B, 0x57);
                SetTextColors(Color.White);
            }
            else
            {
                BackColor = hover ? Color.FromArgb(245, 245, 245) : Color.White;
                SetTextColors(Color.Black);
            }

            if (!IsSelected)
                BorderStyle = BorderStyle.None;
        }

        private void SetTextColors(Color color)
        {
            categoryLabel.ForeColor = color;
            producerLabel.ForeColor = color;
            descriptionLabel.ForeColor = color;
            providerLabel.ForeColor = color;
            countLabel.ForeColor = color;
            typeLabel.ForeColor = color;
            discountLabel.ForeColor = color;
            if (color == Color.Black)
            {
                finalPriceLabel.ForeColor = Color.Black;
            }
        }

        private void LoadProductImage()
        {
            try
            {
                var picturePath = ResolvePicturePath(product.PhotoPath);
                if (!string.IsNullOrWhiteSpace(picturePath) && File.Exists(picturePath))
                {
                    using (var stream = new FileStream(picturePath, FileMode.Open, FileAccess.Read))
                    using (var image = Image.FromStream(stream))
                    {
                        ProductPicture.Image = new Bitmap(image);
                    }
                    return;
                }

                var defaultPath = ResolvePicturePath(Path.Combine("imgs", "picture.png"));
                if (!string.IsNullOrWhiteSpace(defaultPath) && File.Exists(defaultPath))
                {
                    using (var stream = new FileStream(defaultPath, FileMode.Open, FileAccess.Read))
                    using (var image = Image.FromStream(stream))
                    {
                        ProductPicture.Image = new Bitmap(image);
                    }
                    return;
                }

                ProductPicture.Image = null;
            }
            catch
            {
                ProductPicture.Image = null;
            }
        }

        private string ResolvePicturePath(string originalPath)
        {
            if (string.IsNullOrWhiteSpace(originalPath))
                return null;

            if (File.Exists(originalPath))
                return originalPath;

            var normalized = originalPath.Replace('/', Path.DirectorySeparatorChar)
                                         .Replace('\\', Path.DirectorySeparatorChar);

            var fileName = Path.GetFileName(normalized);
            var appBase = AppDomain.CurrentDomain.BaseDirectory;

            var candidates = new[]
            {
                Path.Combine(appBase, normalized.TrimStart(Path.DirectorySeparatorChar)),
                Path.Combine(appBase, "imgs", fileName),
                Path.Combine(appBase, fileName)
            };

            return candidates.FirstOrDefault(File.Exists);
        }
    }
}
