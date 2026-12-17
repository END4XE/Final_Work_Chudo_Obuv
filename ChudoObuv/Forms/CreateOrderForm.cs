using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Forms
{
    public class CreateOrderForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly List<CartItem> _cart = new List<CartItem>();
        private List<Product> _allProducts = new List<Product>();
        private ComboBox _clientComboBox = null!;
        private TextBox _searchTextBox = null!;
        private DataGridView _productsGrid = null!;
        private Label _cartCountLabel = null!;

        public bool OrderCreated { get; private set; }

        public CreateOrderForm()
        {
            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            Text = "Чудо Обувь — Создание заказа";
            Size = new Size(880, 550);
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
                Text = "Клиент:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            _clientComboBox = new ComboBox
            {
                Location = new Point(90, 16),
                Width = 320,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var searchLabel = new Label
            {
                Text = "Поиск по наименованию:",
                Location = new Point(430, 20),
                AutoSize = true
            };

            _searchTextBox = new TextBox
            {
                Location = new Point(620, 16),
                Width = 225,
                PlaceholderText = "Введите название модели..."
            };
            _searchTextBox.TextChanged += (s, e) => ApplySearch();

            _productsGrid = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(825, 365),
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
                HeaderText = "Наименование",
                DataPropertyName = "ProductName",
                Width = 335
            };
            var colCat = new DataGridViewTextBoxColumn
            {
                HeaderText = "Категория",
                DataPropertyName = "CategoryName",
                Width = 135
            };
            var colPrice = new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена (руб.)",
                DataPropertyName = "FinalPrice",
                Width = 105
            };
            colPrice.DefaultCellStyle.Format = "N2";

            var colStock = new DataGridViewTextBoxColumn
            {
                HeaderText = "Остаток",
                DataPropertyName = "TotalQuantity",
                Width = 90
            };

            _productsGrid.Columns.AddRange(colManuf, colName, colCat, colPrice, colStock);
            _productsGrid.CellDoubleClick += ProductsGrid_CellDoubleClick;

            var selectBtn = new Button
            {
                Text = "Выбрать размер и добавить",
                Location = new Point(20, 442),
                Size = new Size(225, 38),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            selectBtn.FlatAppearance.BorderSize = 0;
            selectBtn.Click += (s, e) => OpenSelectedProduct();

            _cartCountLabel = new Label
            {
                Text = "Позиций в заказе: 0",
                Location = new Point(265, 451),
                Font = AppConfig.BoldFont,
                AutoSize = true
            };

            var finishBtn = new Button
            {
                Text = "Перейти к оформлению",
                Location = new Point(535, 442),
                Size = new Size(195, 38),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            finishBtn.FlatAppearance.BorderSize = 0;
            finishBtn.Click += FinishBtn_Click;

            var backBtn = new Button
            {
                Text = "Назад",
                Location = new Point(745, 442),
                Size = new Size(100, 38),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.Click += (s, e) => Close();

            Controls.Add(clientLabel);
            Controls.Add(_clientComboBox);
            Controls.Add(searchLabel);
            Controls.Add(_searchTextBox);
            Controls.Add(_productsGrid);
            Controls.Add(selectBtn);
            Controls.Add(_cartCountLabel);
            Controls.Add(finishBtn);
            Controls.Add(backBtn);
        }

        private void LoadData()
        {
            try
            {
                _clientComboBox.DataSource = _db.GetAllUsers();
                _allProducts = _db.GetProducts();
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке каталога и списка клиентов: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ApplySearch()
        {
            string query = _searchTextBox.Text.Trim().ToLower();
            List<Product> filtered = string.IsNullOrEmpty(query)
                ? _allProducts
                : _allProducts.Where(p => p.ProductName.ToLower().Contains(query)).ToList();

            _productsGrid.DataSource = null;
            _productsGrid.DataSource = filtered;
        }

        private void ProductsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenSelectedProduct();
            }
        }

        private void OpenSelectedProduct()
        {
            if (_productsGrid.SelectedRows.Count == 0 || _productsGrid.SelectedRows[0].DataBoundItem is not Product product)
            {
                MessageBox.Show(
                    "Выберите модель обуви из таблицы, чтобы перейти к выбору размера и количества.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var detailsForm = new ProductDetailsForm(product, _cart);
            if (detailsForm.ShowDialog(this) == DialogResult.OK)
            {
                _cartCountLabel.Text = $"Позиций в заказе: {_cart.Count}";
            }
        }

        private void FinishBtn_Click(object? sender, EventArgs e)
        {
            if (_clientComboBox.SelectedItem is not User selectedClient)
            {
                MessageBox.Show(
                    "Выберите клиента из выпадающего списка.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var cartForm = new CartForm(selectedClient, _cart);
            cartForm.ShowDialog(this);
            _cartCountLabel.Text = $"Позиций в заказе: {_cart.Count}";

            if (cartForm.OrderConfirmed)
            {
                OrderCreated = true;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
