using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Forms
{
    public class OrdersForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly User _currentUser;
        private DataGridView _ordersGrid = null!;
        private List<Order> _orders = new List<Order>();

        public bool DataChanged { get; private set; }

        public OrdersForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponents();
            LoadOrders();
        }

        private void InitializeComponents()
        {
            Text = "Чудо Обувь — Список заказов";
            Size = new Size(840, 510);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppConfig.MainBackground;
            Font = AppConfig.MainFont;

            Icon? icon = AppConfig.GetAppIcon();
            if (icon != null)
            {
                Icon = icon;
            }

            var headerLabel = new Label
            {
                Text = "Управление заказами",
                Font = AppConfig.HeaderFont,
                Location = new Point(20, 15),
                AutoSize = true
            };

            var userLabel = new Label
            {
                Text = _currentUser.FullName,
                Font = AppConfig.BoldFont,
                Location = new Point(420, 18),
                Size = new Size(380, 24),
                TextAlign = ContentAlignment.MiddleRight
            };

            _ordersGrid = new DataGridView
            {
                Location = new Point(20, 55),
                Size = new Size(780, 345),
                AutoGenerateColumns = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = AppConfig.MainBackground,
                Font = AppConfig.MainFont,
                RowHeadersVisible = false
            };

            var colId = new DataGridViewTextBoxColumn
            {
                HeaderText = "№ заказа",
                DataPropertyName = "OrderId",
                Width = 90
            };
            var colDate = new DataGridViewTextBoxColumn
            {
                HeaderText = "Дата заказа",
                DataPropertyName = "OrderDate",
                Width = 140
            };
            colDate.DefaultCellStyle.Format = "dd.MM.yyyy";

            var colClient = new DataGridViewTextBoxColumn
            {
                HeaderText = "ФИО клиента",
                DataPropertyName = "ClientFullName",
                Width = 370
            };
            var colAmount = new DataGridViewTextBoxColumn
            {
                HeaderText = "Итоговая сумма (руб.)",
                DataPropertyName = "TotalAmount",
                Width = 165
            };
            colAmount.DefaultCellStyle.Format = "N2";

            _ordersGrid.Columns.AddRange(colId, colDate, colClient, colAmount);
            _ordersGrid.CellDoubleClick += (s, e) => OpenDetails();

            var addBtn = new Button
            {
                Text = "Добавить заказ",
                Location = new Point(20, 415),
                Size = new Size(155, 36),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            addBtn.FlatAppearance.BorderSize = 0;
            addBtn.Click += AddBtn_Click;

            var detailsBtn = new Button
            {
                Text = _currentUser.IsAdmin ? "Состав / Редактировать" : "Просмотр состава",
                Location = new Point(190, 415),
                Size = new Size(200, 36),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            detailsBtn.FlatAppearance.BorderSize = 0;
            detailsBtn.Click += (s, e) => OpenDetails();

            var deleteBtn = new Button
            {
                Text = "Удалить заказ",
                Location = new Point(405, 415),
                Size = new Size(145, 36),
                BackColor = AppConfig.LowStockColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            deleteBtn.FlatAppearance.BorderSize = 0;
            deleteBtn.Click += DeleteBtn_Click;

            var backBtn = new Button
            {
                Text = "Назад",
                Location = new Point(700, 415),
                Size = new Size(100, 36),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.Click += (s, e) => Close();

            Controls.Add(headerLabel);
            Controls.Add(userLabel);
            Controls.Add(_ordersGrid);
            Controls.Add(addBtn);
            Controls.Add(detailsBtn);
            Controls.Add(deleteBtn);
            Controls.Add(backBtn);
        }

        private void LoadOrders()
        {
            try
            {
                _orders = _db.GetOrders();
                _ordersGrid.DataSource = null;
                _ordersGrid.DataSource = _orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке списка заказов: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddBtn_Click(object? sender, EventArgs e)
        {
            using var createForm = new CreateOrderForm();
            if (createForm.ShowDialog(this) == DialogResult.OK && createForm.OrderCreated)
            {
                DataChanged = true;
                LoadOrders();
            }
        }

        private void OpenDetails()
        {
            if (_ordersGrid.SelectedRows.Count == 0 || _ordersGrid.SelectedRows[0].DataBoundItem is not Order selected)
            {
                MessageBox.Show(
                    "Выберите заказ из списка для просмотра состава.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var detailsForm = new OrderDetailsForm(selected, _currentUser);
            detailsForm.ShowDialog(this);

            if (detailsForm.Changed)
            {
                DataChanged = true;
                LoadOrders();
            }
        }

        private void DeleteBtn_Click(object? sender, EventArgs e)
        {
            if (_ordersGrid.SelectedRows.Count == 0 || _ordersGrid.SelectedRows[0].DataBoundItem is not Order selected)
            {
                MessageBox.Show(
                    "Выберите заказ в таблице, который нужно удалить.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Вы уверены, что хотите безвозвратно удалить заказ №{selected.OrderId} клиента {selected.ClientFullName}? Все пары из заказа вернутся на склад.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _db.DeleteOrder(selected.OrderId);
                DataChanged = true;
                LoadOrders();
                MessageBox.Show(
                    $"Заказ №{selected.OrderId} успешно удален.",
                    "Заказ удален",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при удалении заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
