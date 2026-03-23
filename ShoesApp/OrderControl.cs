using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ShoesApp
{
    public partial class OrderControl : UserControl
    {
        private readonly Orders order;
        private readonly ShoesDataClassesDataContext dbContext;

        [Browsable(false)]
        public bool IsSelected { get; private set; }

        [Browsable(false)]
        public Orders Order => order;

        public event EventHandler<OrderControl> OrderClicked;
        public event EventHandler<OrderControl> OrderDoubleClicked;

        public OrderControl(Orders order, ShoesDataClassesDataContext context)
        {
            InitializeComponent();
            this.order = order;
            dbContext = context;
            InitializeEvents();
            UpdateOrderInfo();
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
            OrderDoubleClicked?.Invoke(this, this);
        }

        private void Control_Click(object sender, EventArgs e)
        {
            if (e is MouseEventArgs me && me.Clicks > 1)
                return;

            SetSelected(true);
            OrderClicked?.Invoke(this, this);
        }

        private void Control_MouseEnter(object sender, EventArgs e)
        {
            if (!IsSelected)
            {
                BackColor = Color.FromArgb(245, 245, 245);
                Cursor = Cursors.Hand;
            }
        }

        private void Control_MouseLeave(object sender, EventArgs e)
        {
            if (!IsSelected)
            {
                UpdateVisualState();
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
            }
            else
            {
                UpdateVisualState();
            }
        }

        private void UpdateOrderInfo()
        {
            lblCode.Text = $"Заказ #{order.OrderNumber}";
            lblStatus.Text = $"Статус: {order.OrderStatus}";
            lblAddress.Text = $"Пункт выдачи: {order.PickupPoints?.Address ?? "Не указан"}";
            lblOrderDate.Text = $"Дата заказа: {order.OrderDate:dd.MM.yyyy}";
            lblDeliveryDate.Text = $"Доставка: {order.DeliveryDate:dd.MM.yyyy}";
            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            BackColor = Color.White;
            BorderStyle = BorderStyle.None;
        }
    }
}
