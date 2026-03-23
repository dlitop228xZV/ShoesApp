using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ShoesApp
{
    public partial class UserForm : Form
    {
        protected Users currentUser;
        protected bool isGuest;
        protected bool isManager;
        protected bool isAdmin;
        protected ShoesDataClassesDataContext dbContext;
        protected static List<Products> allProducts;
        private List<Products> filteredProducts;
        private SortOrder currentSortOrder = SortOrder.None;
        private string currentSearchText = string.Empty;
        private int? selectedProviderId;
        public bool WasLogoutClicked = false;

        private Timer searchTimer;
        private bool isSearchPending;
        private bool isFormLoaded;

        public Products SelectedProduct { get; private set; }
        private ProductControl selectedProductControl;

        private List<Orders> userOrders;
        private OrderControl selectedOrderControl;
        private bool isOrdersLoaded;

        private enum SortOrder
        {
            None,
            CountAscending,
            CountDescending
        }

        public UserForm()
        {
            InitializeComponent();
            isGuest = true;
            Init();
        }

        public UserForm(Users currentUser)
        {
            InitializeComponent();
            this.currentUser = currentUser;
            isGuest = false;
            if (currentUser != null)
            {
                if (currentUser.RoleID == 1)
                {
                    isAdmin = true;
                    isManager = true;
                }
                else if (currentUser.RoleID == 2)
                {
                    isManager = true;
                }
            }
            Init();
        }

        protected void Init()
        {
            dbContext = new ShoesDataClassesDataContext(Properties.Settings.Default.ShoeStoreConnectionString);

            menuStrip1.Visible = isManager || isAdmin;
            управлениеToolStripMenuItem.Visible = isAdmin;
            управлениеЗаказамиToolStripMenuItem1.Visible = isAdmin;

            if (isGuest)
            {
                lblUserInfo.Text = "Гость";
                tableLayoutOrders.Visible = false;
            }
            else
            {
                var role = "Пользователь";
                if (isAdmin) role = "Администратор";
                else if (isManager) role = "Менеджер";
                lblUserInfo.Text = currentUser.FullName + $" ({role})";
            }

            searchTimer = new Timer { Interval = 500 };
            searchTimer.Tick += SearchTimer_Tick;
            Load += UserForm_Load;
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            isFormLoaded = true;
            LoadProducts();
            LoadProviders();
            if (!isGuest)
                LoadOrders();
        }

        private void TabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == tabPageOrders)
            {
                if (isGuest)
                {
                    DisplayOrders();
                }
                else if (!isOrdersLoaded)
                {
                    LoadOrders();
                    isOrdersLoaded = true;
                }
            }
        }

        private void LoadProviders()
        {
            try
            {
                var providers = dbContext.Suppliers.OrderBy(p => p.SupplierName).ToList();
                поПоставщикуToolStripMenuItem.DropDownItems.Clear();

                var allProvidersItem = new ToolStripMenuItem("Все поставщики") { Tag = null };
                allProvidersItem.Click += ProviderMenuItem_Click;
                поПоставщикуToolStripMenuItem.DropDownItems.Add(allProvidersItem);
                поПоставщикуToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());

                foreach (var provider in providers)
                {
                    var providerItem = new ToolStripMenuItem(provider.SupplierName) { Tag = provider.SupplierID };
                    providerItem.Click += ProviderMenuItem_Click;
                    поПоставщикуToolStripMenuItem.DropDownItems.Add(providerItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProviderMenuItem_Click(object sender, EventArgs e)
        {
            if (!(sender is ToolStripMenuItem menuItem))
                return;

            foreach (var item in поПоставщикуToolStripMenuItem.DropDownItems.OfType<ToolStripMenuItem>())
            {
                item.Checked = false;
                item.Font = new Font(item.Font, FontStyle.Regular);
            }

            menuItem.Checked = true;
            menuItem.Font = new Font(menuItem.Font, FontStyle.Bold);
            selectedProviderId = menuItem.Tag as int?;
            ApplyFiltersAndSort();
        }

        private void toolStripTextBox1_Enter(object sender, EventArgs e)
        {
            if (toolStripTextBox1.Text == "Поиск...")
            {
                toolStripTextBox1.Text = string.Empty;
                toolStripTextBox1.ForeColor = SystemColors.ControlText;
            }
        }

        private void toolStripTextBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(toolStripTextBox1.Text))
            {
                toolStripTextBox1.Text = "Поиск...";
                toolStripTextBox1.ForeColor = Color.Gray;
            }
        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            searchTimer.Stop();
            searchTimer.Start();
            isSearchPending = true;
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            searchTimer.Stop();
            if (!isSearchPending || !isFormLoaded)
                return;

            isSearchPending = false;
            var newSearchText = toolStripTextBox1.Text == "Поиск..." ? string.Empty : toolStripTextBox1.Text.Trim();
            if (currentSearchText == newSearchText)
                return;

            currentSearchText = newSearchText;
            ApplyFiltersAndSort();
        }

        protected void LoadProducts()
        {
            try
            {
                if (!isFormLoaded) return;
                allProducts = dbContext.Products.ToList();
                ApplyFiltersAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFiltersAndSort()
        {
            if (!isFormLoaded || allProducts == null) return;

            var temp = allProducts.ToList();
            if (selectedProviderId.HasValue)
                temp = temp.Where(p => p.SupplierID == selectedProviderId.Value).ToList();

            if (!string.IsNullOrWhiteSpace(currentSearchText))
            {
                var searchLower = currentSearchText.ToLower();
                temp = temp.Where(p =>
                    (!string.IsNullOrWhiteSpace(p.ArticleNumber) && p.ArticleNumber.ToLower().Contains(searchLower)) ||
                    (!string.IsNullOrWhiteSpace(p.ProductName) && p.ProductName.ToLower().Contains(searchLower)) ||
                    (!string.IsNullOrWhiteSpace(p.Description) && p.Description.ToLower().Contains(searchLower)) ||
                    (p.Categories != null && !string.IsNullOrWhiteSpace(p.Categories.CategoryName) && p.Categories.CategoryName.ToLower().Contains(searchLower)) ||
                    (p.Manufacturers != null && !string.IsNullOrWhiteSpace(p.Manufacturers.ManufacturerName) && p.Manufacturers.ManufacturerName.ToLower().Contains(searchLower)) ||
                    (p.Suppliers != null && !string.IsNullOrWhiteSpace(p.Suppliers.SupplierName) && p.Suppliers.SupplierName.ToLower().Contains(searchLower))
                ).ToList();
            }

            switch (currentSortOrder)
            {
                case SortOrder.CountAscending:
                    temp = temp.OrderBy(p => p.StockQuantity).ToList();
                    break;
                case SortOrder.CountDescending:
                    temp = temp.OrderByDescending(p => p.StockQuantity).ToList();
                    break;
            }

            filteredProducts = temp;
            DisplayProducts();
            UpdateFilterInfoLabel();
        }

        private void UpdateFilterInfoLabel()
        {
            if (!selectedProviderId.HasValue)
                return;

            var provider = dbContext.Suppliers.FirstOrDefault(p => p.SupplierID == selectedProviderId.Value);
            if (provider != null)
                Text = $"Магазин обуви — фильтр: {provider.SupplierName}";
        }

        private void DisplayProducts()
        {
            if (!isFormLoaded) return;
            try
            {
                tableLayoutProducts.SuspendLayout();
                foreach (var productCard in tableLayoutProducts.Controls.OfType<ProductControl>().ToList())
                {
                    productCard.ProductClicked -= ProductCard_ProductClicked;
                    productCard.MouseDoubleClick -= ProductCard_MouseDoubleClick;
                }

                tableLayoutProducts.Controls.Clear();
                tableLayoutProducts.RowStyles.Clear();

                if (filteredProducts != null && filteredProducts.Count > 0)
                {
                    tableLayoutProducts.Visible = true;
                    int columns = Math.Min(4, filteredProducts.Count);
                    int rows = (int)Math.Ceiling(filteredProducts.Count / (double)columns);
                    for (int i = 0; i < rows; i++)
                        tableLayoutProducts.RowStyles.Add(new RowStyle(SizeType.Absolute, 185));

                    for (int i = 0; i < filteredProducts.Count; i++)
                    {
                        var productCard = new ProductControl(filteredProducts[i], dbContext);
                        productCard.ProductClicked += ProductCard_ProductClicked;
                        productCard.MouseDoubleClick += ProductCard_MouseDoubleClick;
                        tableLayoutProducts.Controls.Add(productCard, i % columns, i / columns);
                    }
                }
                else
                {
                    tableLayoutProducts.Visible = false;
                    var noProductsLabel = new Label
                    {
                        Text = "Товары не найдены",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        ForeColor = Color.Gray
                    };
                    tableLayoutProducts.Controls.Add(noProductsLabel, 0, 0);
                    tableLayoutProducts.SetColumnSpan(noProductsLabel, 4);
                    tableLayoutProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                }
            }
            finally
            {
                tableLayoutProducts.ResumeLayout();
            }
        }

        private void ProductCard_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (!(sender is ProductControl productControl))
                return;

            if (selectedProductControl != null && selectedProductControl != productControl)
                selectedProductControl.SetSelected(false);

            selectedProductControl = productControl;
            SelectedProduct = productControl.Product;
            selectedProductControl.SetSelected(true);
            редактироватьТоварtoolStripMenuItem_Click(sender, e);
        }

        private void ProductCard_ProductClicked(object sender, ProductControl productControl)
        {
            if (selectedProductControl != null && selectedProductControl != productControl)
                selectedProductControl.SetSelected(false);

            selectedProductControl = productControl;
            SelectedProduct = productControl.Product;
        }

        public void ClearProductSelection()
        {
            if (selectedProductControl != null)
            {
                selectedProductControl.SetSelected(false);
                selectedProductControl = null;
            }
            SelectedProduct = null;
        }

        public Products GetSelectedProduct() => SelectedProduct;

        public int GetSelectedProductId() => SelectedProduct?.ProductID ?? 0;

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            WasLogoutClicked = true;
            Close();
        }

        public void RefreshProducts(List<Products> products)
        {
            LoadProducts();
            ClearProductSelection();
        }

        private void sortByCountUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!isFormLoaded) return;
            currentSortOrder = SortOrder.CountAscending;
            ApplyFiltersAndSort();
        }

        private void sortByCountDownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentSortOrder = SortOrder.CountDescending;
            ApplyFiltersAndSort();
        }

        private void добавитьТоварToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new EditForm(null, dbContext))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    LoadProviders();
                }
            }
        }

        private void редактироватьТоварtoolStripMenuItem_Click(object sender, EventArgs e)
        {
            var selectedProduct = GetSelectedProduct();
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new EditForm(selectedProduct, dbContext))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void удалитьТоварToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var selectedProduct = GetSelectedProduct();
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var deleteContext = new ShoesDataClassesDataContext(Properties.Settings.Default.ShoeStoreConnectionString))
                {
                    var orderItems = deleteContext.OrderItems.Where(x => x.ProductID == selectedProduct.ProductID).ToList();
                    deleteContext.OrderItems.DeleteAllOnSubmit(orderItems);
                    var product = deleteContext.Products.FirstOrDefault(x => x.ProductID == selectedProduct.ProductID);
                    if (product != null)
                        deleteContext.Products.DeleteOnSubmit(product);
                    deleteContext.SubmitChanges();
                }

                dbContext = new ShoesDataClassesDataContext(Properties.Settings.Default.ShoeStoreConnectionString);
                LoadProducts();
                LoadProviders();
                MessageBox.Show("Товар успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления товара: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrders()
        {
            try
            {
                if (isGuest)
                {
                    userOrders = new List<Orders>();
                }
                else if (isAdmin || isManager)
                {
                    userOrders = dbContext.Orders.OrderByDescending(o => o.OrderDate).ToList();
                }
                else
                {
                    userOrders = dbContext.Orders.Where(o => o.ClientID == currentUser.UserID).OrderByDescending(o => o.OrderDate).ToList();
                }

                DisplayOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayOrders()
        {
            try
            {
                tableLayoutOrders.SuspendLayout();
                foreach (var orderCard in tableLayoutOrders.Controls.OfType<OrderControl>().ToList())
                {
                    orderCard.OrderClicked -= OrderCard_OrderClicked;
                    orderCard.OrderDoubleClicked -= OrderCard_OrderDoubleClicked;
                }

                tableLayoutOrders.Controls.Clear();
                tableLayoutOrders.RowStyles.Clear();

                if (isGuest)
                {
                    tableLayoutOrders.Visible = false;
                    panelOrders.Controls.Clear();
                    panelOrders.Controls.Add(new Label
                    {
                        Text = "Авторизуйтесь, чтобы видеть заказы",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        ForeColor = Color.Gray
                    });
                    return;
                }

                if (userOrders != null && userOrders.Count > 0)
                {
                    tableLayoutOrders.Visible = true;
                    int columns = Math.Min(3, userOrders.Count);
                    int rows = (int)Math.Ceiling(userOrders.Count / (double)columns);
                    for (int i = 0; i < rows; i++)
                        tableLayoutOrders.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));

                    for (int i = 0; i < userOrders.Count; i++)
                    {
                        var orderCard = new OrderControl(userOrders[i], dbContext);
                        orderCard.OrderClicked += OrderCard_OrderClicked;
                        orderCard.OrderDoubleClicked += OrderCard_OrderDoubleClicked;
                        tableLayoutOrders.Controls.Add(orderCard, i % columns, i / columns);
                    }
                }
                else
                {
                    tableLayoutOrders.Visible = false;
                    panelOrders.Controls.Clear();
                    panelOrders.Controls.Add(new Label
                    {
                        Text = "Заказов нет",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        ForeColor = Color.Gray
                    });
                }
            }
            finally
            {
                tableLayoutOrders.ResumeLayout();
            }
        }

        private void OrderCard_OrderClicked(object sender, OrderControl orderControl)
        {
            if (selectedOrderControl != null && selectedOrderControl != orderControl)
                selectedOrderControl.SetSelected(false);

            selectedOrderControl = orderControl;
        }

        private void OrderCard_OrderDoubleClicked(object sender, OrderControl orderControl)
        {
            if (selectedOrderControl != null && selectedOrderControl != orderControl)
                selectedOrderControl.SetSelected(false);

            selectedOrderControl = orderControl;
            selectedOrderControl.SetSelected(true);
            using (var form = new OrderEditForm(orderControl.Order, dbContext))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadOrders();
            }
        }

        private void управлениеЗаказамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControlMain.SelectedTab = tabPageOrders;
            if (!isOrdersLoaded && !isGuest)
            {
                LoadOrders();
                isOrdersLoaded = true;
            }
        }

        public void ResetProviderFilter()
        {
            selectedProviderId = null;
            foreach (var item in поПоставщикуToolStripMenuItem.DropDownItems.OfType<ToolStripMenuItem>())
            {
                item.Checked = false;
                item.Font = new Font(item.Font, FontStyle.Regular);
            }
        }

        private void добавитьЗаказToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new OrderEditForm(null, dbContext))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadOrders();
            }
        }

        private void удалитьЗаказToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedOrderControl == null)
            {
                MessageBox.Show("Выберите заказ для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Удалить выбранный заказ?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var deleteContext = new ShoesDataClassesDataContext(Properties.Settings.Default.ShoeStoreConnectionString))
                {
                    var items = deleteContext.OrderItems.Where(x => x.OrderID == selectedOrderControl.Order.OrderID).ToList();
                    deleteContext.OrderItems.DeleteAllOnSubmit(items);
                    var order = deleteContext.Orders.FirstOrDefault(x => x.OrderID == selectedOrderControl.Order.OrderID);
                    if (order != null)
                        deleteContext.Orders.DeleteOnSubmit(order);
                    deleteContext.SubmitChanges();
                }

                dbContext = new ShoesDataClassesDataContext(Properties.Settings.Default.ShoeStoreConnectionString);
                LoadOrders();
                selectedOrderControl = null;
                MessageBox.Show("Заказ успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
