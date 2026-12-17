using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Forms
{
    public class OrderDetailsForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly Order _order;
        private readonly User _currentUser;
        private DateTimePicker _datePicker = null!;
        private DataGridView _itemsGrid = null!;
        private Label _totalLabel = null!;
        private List<OrderItem> _items = new List<OrderItem>();

        public bool Changed { get; private set; }

        public OrderDetailsForm(Order order, User currentUser)
        {
            _order = order;
            _currentUser = currentUser;
            InitializeComponents();
            LoadItems();
        }

        private void InitializeComponents()
        {
            Text = $"Чудо Обувь — Состав заказа №{_order.OrderId}";
            Size = new Size(840, 490);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppConfig.MainBackground;
            Font = AppConfig.MainFont;

            Icon? icon = AppConfig.GetAppIcon();
            if (icon != null)
            {
                Icon = icon;
            }

            var clientLabel = new Label
            {
                Text = $"Клиент: {_order.ClientFullName}",
                Font = AppConfig.HeaderFont,
                Location = new Point(20, 15),
                AutoSize = true
            };

            var dateLabel = new Label
            {
                Text = "Дата заказа:",
                Location = new Point(20, 52),
                AutoSize = true
            };

            _datePicker = new DateTimePicker
            {
                Location = new Point(120, 48),
                Width = 155,
                Format = DateTimePickerFormat.Short,
                Value = _order.OrderDate,
                Enabled = _currentUser.IsAdmin
            };

            var saveDateBtn = new Button
            {
                Text = "Сохранить дату",
                Location = new Point(290, 46),
                Size = new Size(140, 30),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Visible = _currentUser.IsAdmin
            };
            saveDateBtn.FlatAppearance.BorderSize = 0;
            saveDateBtn.Click += SaveDateBtn_Click;

            _itemsGrid = new DataGridView
            {
                Location = new Point(20, 90),
                Size = new Size(780, 260),
                AutoGenerateColumns = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = AppConfig.MainBackground,
                Font = AppConfig.MainFont,
                RowHeadersVisible = false
            };

            var colManuf = new DataGridViewTextBoxColumn
            {
                HeaderText = "Производство",
                DataPropertyName = "ManufacturerName",
                Width = 145
            };
            var colName = new DataGridViewTextBoxColumn
            {
                HeaderText = "Наименование товара",
                DataPropertyName = "ProductName",
                Width = 270
            };
            var colSize = new DataGridViewTextBoxColumn
            {
                HeaderText = "Размер",
                DataPropertyName = "SizeValue",
                Width = 70
            };
            colSize.DefaultCellStyle.Format = "0.#";

            var colQty = new DataGridViewTextBoxColumn
            {
                HeaderText = "Кол-во",
                DataPropertyName = "Quantity",
                Width = 70
            };
            var colPrice = new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена за ед.",
                DataPropertyName = "UnitPrice",
                Width = 105
            };
            colPrice.DefaultCellStyle.Format = "N2";

            var colSum = new DataGridViewTextBoxColumn
            {
                HeaderText = "Сумма",
                DataPropertyName = "LineTotal",
                Width = 110
            };
            colSum.DefaultCellStyle.Format = "N2";

            _itemsGrid.Columns.AddRange(colManuf, colName, colSize, colQty, colPrice, colSum);

            _totalLabel = new Label
            {
                Location = new Point(20, 360),
                Font = AppConfig.HeaderFont,
                AutoSize = true
            };

            var deleteItemBtn = new Button
            {
                Text = "Удалить позицию",
                Location = new Point(20, 398),
                Size = new Size(160, 36),
                BackColor = AppConfig.LowStockColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Visible = _currentUser.IsAdmin
            };
            deleteItemBtn.FlatAppearance.BorderSize = 0;
            deleteItemBtn.Click += DeleteItemBtn_Click;

            var backBtn = new Button
            {
                Text = "Назад",
                Location = new Point(700, 398),
                Size = new Size(100, 36),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.Click += (s, e) => Close();

            Controls.Add(clientLabel);
            Controls.Add(dateLabel);
            Controls.Add(_datePicker);
            Controls.Add(saveDateBtn);
            Controls.Add(_itemsGrid);
            Controls.Add(_totalLabel);
            Controls.Add(deleteItemBtn);
            Controls.Add(backBtn);
        }

        private void LoadItems()
        {
            try
            {
                _items = _db.GetOrderItems(_order.OrderId);
                _itemsGrid.DataSource = null;
                _itemsGrid.DataSource = _items;
                decimal total = _items.Sum(i => i.LineTotal);
                _totalLabel.Text = $"Итоговая сумма по заказу: {total:N2} руб.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке состава заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SaveDateBtn_Click(object? sender, EventArgs e)
        {
            try
            {
                _db.UpdateOrderDate(_order.OrderId, _datePicker.Value.Date);
                Changed = true;
                MessageBox.Show(
                    $"Дата заказа №{_order.OrderId} изменена на {_datePicker.Value:dd.MM.yyyy}.",
                    "Дата обновлена",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось сохранить новую дату заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DeleteItemBtn_Click(object? sender, EventArgs e)
        {
            if (_itemsGrid.SelectedRows.Count == 0 || _itemsGrid.SelectedRows[0].DataBoundItem is not OrderItem item)
            {
                MessageBox.Show(
                    "Выберите товарную позицию в таблице для удаления.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Удалить позицию «{item.ProductName}» (размер {item.SizeValue:0.#}, {item.Quantity} шт.) из заказа? Действие необратимо, пары вернутся на склад.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _db.DeleteOrderItem(item.OrderItemId);
                Changed = true;
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при удалении позиции: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
