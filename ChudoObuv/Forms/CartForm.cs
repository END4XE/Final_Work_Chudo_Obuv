using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Forms
{
    public class CartForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly User _client;
        private readonly List<CartItem> _cart;
        private DataGridView _grid = null!;
        private Label _totalLabel = null!;

        public bool OrderConfirmed { get; private set; }

        public CartForm(User client, List<CartItem> cart)
        {
            _client = client;
            _cart = cart;
            InitializeComponents();
            RefreshGrid();
        }

        private void InitializeComponents()
        {
            Text = "Чудо Обувь — Оформление заказа";
            Size = new Size(840, 490);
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
                Text = $"Оформление заказа для клиента: {_client.FullName}",
                Font = AppConfig.HeaderFont,
                Location = new Point(20, 15),
                AutoSize = true
            };

            _grid = new DataGridView
            {
                Location = new Point(20, 55),
                Size = new Size(780, 290),
                AutoGenerateColumns = false,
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
                Width = 145,
                ReadOnly = true
            };
            var colName = new DataGridViewTextBoxColumn
            {
                HeaderText = "Наименование",
                DataPropertyName = "ProductName",
                Width = 260,
                ReadOnly = true
            };
            var colSize = new DataGridViewTextBoxColumn
            {
                HeaderText = "Размер",
                DataPropertyName = "SizeValue",
                Width = 70,
                ReadOnly = true
            };
            colSize.DefaultCellStyle.Format = "0.#";

            var colQty = new DataGridViewTextBoxColumn
            {
                Name = "QuantityColumn",
                HeaderText = "Кол-во",
                DataPropertyName = "Quantity",
                Width = 75,
                ReadOnly = false
            };
            var colPrice = new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена (руб.)",
                DataPropertyName = "UnitPrice",
                Width = 105,
                ReadOnly = true
            };
            colPrice.DefaultCellStyle.Format = "N2";

            var colTotal = new DataGridViewTextBoxColumn
            {
                HeaderText = "Сумма (руб.)",
                DataPropertyName = "LineTotal",
                Width = 115,
                ReadOnly = true
            };
            colTotal.DefaultCellStyle.Format = "N2";

            _grid.Columns.AddRange(colManuf, colName, colSize, colQty, colPrice, colTotal);
            _grid.CellValidating += Grid_CellValidating;
            _grid.CellEndEdit += Grid_CellEndEdit;
            _grid.DataError += Grid_DataError;

            _totalLabel = new Label
            {
                Location = new Point(20, 355),
                Font = AppConfig.HeaderFont,
                AutoSize = true
            };

            var removeBtn = new Button
            {
                Text = "Удалить позицию",
                Location = new Point(20, 395),
                Size = new Size(155, 36),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            removeBtn.FlatAppearance.BorderSize = 0;
            removeBtn.Click += RemoveBtn_Click;

            var clearBtn = new Button
            {
                Text = "Отказаться от заказа",
                Location = new Point(190, 395),
                Size = new Size(175, 36),
                BackColor = AppConfig.LowStockColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            clearBtn.FlatAppearance.BorderSize = 0;
            clearBtn.Click += ClearBtn_Click;

            var confirmBtn = new Button
            {
                Text = "Подтвердить заказ",
                Location = new Point(520, 395),
                Size = new Size(170, 36),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            confirmBtn.FlatAppearance.BorderSize = 0;
            confirmBtn.Click += ConfirmBtn_Click;

            var backBtn = new Button
            {
                Text = "Назад",
                Location = new Point(700, 395),
                Size = new Size(100, 36),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.Click += (s, e) => Close();

            Controls.Add(headerLabel);
            Controls.Add(_grid);
            Controls.Add(_totalLabel);
            Controls.Add(removeBtn);
            Controls.Add(clearBtn);
            Controls.Add(confirmBtn);
            Controls.Add(backBtn);
        }

        private void RefreshGrid()
        {
            _grid.DataSource = null;
            _grid.DataSource = _cart;
            decimal total = _cart.Sum(i => i.LineTotal);
            _totalLabel.Text = $"Итоговая сумма по заказу: {total:N2} руб.";
        }

        private void Grid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (_grid.Columns[e.ColumnIndex].Name != "QuantityColumn")
            {
                return;
            }

            if (_grid.Rows[e.RowIndex].DataBoundItem is not CartItem item)
            {
                return;
            }

            string input = e.FormattedValue?.ToString()?.Trim() ?? string.Empty;
            if (!int.TryParse(input, out int parsed) || parsed <= 0)
            {
                e.Cancel = true;
                MessageBox.Show(
                    "В поле «Кол-во» можно вводить только целое число больше 0. Исправьте значение или нажмите Esc для отмены.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (parsed > item.MaxAvailable)
            {
                e.Cancel = true;
                MessageBox.Show(
                    $"Для позиции «{item.ProductName}» (размер {item.SizeValue:0.#}) доступно не более {item.MaxAvailable} пар. Введите число от 1 до {item.MaxAvailable}.",
                    "Превышение остатка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void Grid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show(
                "Введено некорректное значение количества. Укажите целое положительное число.",
                "Ошибка ввода",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            e.ThrowException = false;
        }

        private void Grid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            RefreshGrid();
        }

        private void RemoveBtn_Click(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0 || _grid.SelectedRows[0].DataBoundItem is not CartItem item)
            {
                MessageBox.Show(
                    "Выберите строку с товарной позицией, которую нужно удалить.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _cart.Remove(item);
            RefreshGrid();
        }

        private void ClearBtn_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                Close();
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите отказаться от заказа? Все добавленные позиции будут удалены из текущего заказа.",
                "Подтверждение отказа",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _cart.Clear();
                Close();
            }
        }

        private void ConfirmBtn_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show(
                    "Список позиций пуст. Вернитесь в каталог и добавьте хотя бы одну пару обуви.",
                    "Невозможно оформить заказ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int orderId = _db.CreateOrder(_client.UserId, DateTime.Today, _cart);
                _cart.Clear();
                OrderConfirmed = true;

                MessageBox.Show(
                    $"Заказ №{orderId} успешно оформлен (дата: {DateTime.Today:dd.MM.yyyy}). Остатки товаров обновлены.",
                    "Заказ оформлен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось оформить заказ: {ex.Message}",
                    "Ошибка оформления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
