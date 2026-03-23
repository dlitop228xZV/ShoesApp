using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ShoesApp
{
    public partial class OrderEditForm : Form
    {
        private readonly ShoesDataClassesDataContext dbContext;
        private Orders order;
        private readonly List<OrderItems> orderItems;
        private readonly bool isNewOrder;

        public OrderEditForm(Orders orderToEdit, ShoesDataClassesDataContext context)
        {
            InitializeComponent();
            dbContext = context;
            if (orderToEdit == null)
            {
                isNewOrder = true;
                Text = "Создание нового заказа";
                order = new Orders
                {
                    OrderDate = DateTime.Today,
                    DeliveryDate = DateTime.Today.AddDays(7),
                    OrderStatus = "Новый",
                    ReceiveCode = GenerateOrderCode().ToString()
                };
                orderItems = new List<OrderItems>();
            }
            else
            {
                isNewOrder = false;
                Text = "Редактирование заказа";
                order = orderToEdit;
                orderItems = dbContext.OrderItems.Where(x => x.OrderID == order.OrderID).ToList();
            }

            LoadComboBoxes();
            LoadOrderData();
            LoadOrderItems();
        }

        private int GenerateOrderCode()
        {
            return new Random().Next(100000, 999999);
        }

        private void LoadComboBoxes()
        {
            try
            {
                cmbUser.DataSource = dbContext.Users.OrderBy(x => x.FullName).ToList();
                cmbUser.DisplayMember = "FullName";
                cmbUser.ValueMember = "UserID";

                cmbStatus.DataSource = new List<string> { "Новый", "В обработке", "Готов к выдаче", "Выдан", "Отменён" };

                cmbAddress.DataSource = dbContext.PickupPoints.OrderBy(x => x.Address).ToList();
                cmbAddress.DisplayMember = "Address";
                cmbAddress.ValueMember = "PointID";

                cmbProduct.DataSource = dbContext.Products.OrderBy(x => x.ArticleNumber).ToList();
                cmbProduct.DisplayMember = "ArticleNumber";
                cmbProduct.ValueMember = "ProductID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadOrderData()
        {
            txtCode.Text = order.ReceiveCode ?? string.Empty;
            dtpOrderDate.Value = order.OrderDate == DateTime.MinValue ? DateTime.Today : order.OrderDate;
            dtpDeliveryDate.Value = order.DeliveryDate == DateTime.MinValue ? DateTime.Today.AddDays(7) : order.DeliveryDate;

            if (order.ClientID > 0) cmbUser.SelectedValue = order.ClientID;
            if (order.PickupPointID > 0) cmbAddress.SelectedValue = order.PickupPointID;
            if (!string.IsNullOrWhiteSpace(order.OrderStatus)) cmbStatus.SelectedItem = order.OrderStatus;
        }

        private void LoadOrderItems()
        {
            dgvOrderItems.Rows.Clear();

            foreach (var item in orderItems)
            {
                var product = dbContext.Products.FirstOrDefault(p => p.ProductID == item.ProductID);
                if (product == null)
                    continue;

                var discount = product.DiscountPercent ?? 0m;
                var total = product.Price * item.Quantity * (100m - discount) / 100m;
                dgvOrderItems.Rows.Add(
                    item.OrderItemID,
                    product.ArticleNumber,
                    product.ProductName ?? product.Description,
                    item.Quantity,
                    product.Price,
                    discount,
                    total);
            }

            CalculateTotal();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            var product = cmbProduct.SelectedItem as Products;
            if (product == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            if (!int.TryParse(txtCount.Text, out var count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            var existingItem = orderItems.FirstOrDefault(oi => oi.ProductID == product.ProductID);
            if (existingItem != null)
            {
                existingItem.Quantity += count;
            }
            else
            {
                orderItems.Add(new OrderItems
                {
                    ProductID = product.ProductID,
                    Quantity = count
                });
            }

            LoadOrderItems();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.SelectedRows.Count == 0)
                return;

            var itemId = Convert.ToInt32(dgvOrderItems.SelectedRows[0].Cells["colId"].Value);
            var item = orderItems.FirstOrDefault(x => x.OrderItemID == itemId)
                       ?? orderItems.FirstOrDefault(x => x.OrderItemID == 0 && x.ProductID == GetProductIdFromSelectedRow());
            if (item != null)
            {
                orderItems.Remove(item);
                LoadOrderItems();
            }
        }

        private int GetProductIdFromSelectedRow()
        {
            if (dgvOrderItems.SelectedRows.Count == 0)
                return 0;

            var article = Convert.ToString(dgvOrderItems.SelectedRows[0].Cells["colArticle"].Value);
            var product = dbContext.Products.FirstOrDefault(x => x.ArticleNumber == article);
            return product?.ProductID ?? 0;
        }

        private void CalculateTotal()
        {
            decimal total = 0m;
            foreach (var item in orderItems)
            {
                var product = dbContext.Products.FirstOrDefault(p => p.ProductID == item.ProductID);
                if (product == null)
                    continue;

                var discount = product.DiscountPercent ?? 0m;
                total += product.Price * item.Quantity * (100m - discount) / 100m;
            }

            lblTotal.Text = $"Итого: {total:N2} ₽";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                if (isNewOrder)
                {
                    order.OrderNumber = GetNextOrderNumber();
                    order.OrderDate = dtpOrderDate.Value;
                    order.DeliveryDate = dtpDeliveryDate.Value;
                    order.ClientID = (int)cmbUser.SelectedValue;
                    order.PickupPointID = (int)cmbAddress.SelectedValue;
                    order.OrderStatus = Convert.ToString(cmbStatus.SelectedItem);
                    order.ReceiveCode = txtCode.Text.Trim();
                    dbContext.Orders.InsertOnSubmit(order);
                    dbContext.SubmitChanges();
                }
                else
                {
                    var orderToSave = dbContext.Orders.First(x => x.OrderID == order.OrderID);
                    orderToSave.OrderDate = dtpOrderDate.Value;
                    orderToSave.DeliveryDate = dtpDeliveryDate.Value;
                    orderToSave.ClientID = (int)cmbUser.SelectedValue;
                    orderToSave.PickupPointID = (int)cmbAddress.SelectedValue;
                    orderToSave.OrderStatus = Convert.ToString(cmbStatus.SelectedItem);
                    orderToSave.ReceiveCode = txtCode.Text.Trim();

                    var oldItems = dbContext.OrderItems.Where(x => x.OrderID == order.OrderID).ToList();
                    dbContext.OrderItems.DeleteAllOnSubmit(oldItems);
                    dbContext.SubmitChanges();
                }

                foreach (var item in orderItems)
                {
                    var orderItem = new OrderItems
                    {
                        OrderID = order.OrderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity
                    };
                    dbContext.OrderItems.InsertOnSubmit(orderItem);
                }

                dbContext.SubmitChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetNextOrderNumber()
        {
            return dbContext.Orders.Any() ? dbContext.Orders.Max(x => x.OrderNumber) + 1 : 1;
        }

        private bool ValidateData()
        {
            if (cmbUser.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return false;
            }

            if (cmbAddress.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Введите код получения!");
                return false;
            }

            if (orderItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар!");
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
