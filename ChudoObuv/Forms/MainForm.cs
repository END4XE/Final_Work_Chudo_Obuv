using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Forms
{
    public class MainForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly List<CartItem> _cart = new List<CartItem>();
        private List<Product> _allProducts = new List<Product>();
        private User? _currentUser;

        private Label _userLabel = null!;
        private Button _authButton = null!;
        private Button _cartButton = null!;
        private Button _ordersButton = null!;
        private Panel _filterPanel = null!;
        private TextBox _searchTextBox = null!;
        private ComboBox _categoryComboBox = null!;
        private ComboBox _sortComboBox = null!;
        private FlowLayoutPanel _catalogPanel = null!;

        public MainForm()
        {
            InitializeComponents();
            LoadInitialData();
            UpdateAuthControls();
        }

        private void InitializeComponents()
        {
            Text = "Чудо Обувь — Каталог товаров";
            Size = new Size(1060, 740);
            MinimumSize = new Size(920, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppConfig.MainBackground;
            Font = AppConfig.MainFont;

            Icon? icon = AppConfig.GetAppIcon();
            if (icon != null)
            {
                Icon = icon;
            }

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88,
                BackColor = AppConfig.SecondaryBackground,
                Padding = new Padding(15, 10, 15, 10)
            };

            var logoBox = new PictureBox
            {
                Location = new Point(15, 11),
                Size = new Size(66, 66),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = AppConfig.LoadImageOrPlaceholder("Чудо Обувь.png")
            };

            var titleLabel = new Label
            {
                Text = "Чудо Обувь",
                Font = new Font("Calibri", 20F, FontStyle.Bold),
                Location = new Point(92, 24),
                AutoSize = true
            };

            _userLabel = new Label
            {
                Text = "Гость",
                Font = AppConfig.BoldFont,
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(530, 12),
                Size = new Size(375, 25)
            };

            _authButton = new Button
            {
                Text = "Войти",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(920, 24),
                Size = new Size(105, 36),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _authButton.FlatAppearance.BorderSize = 0;
            _authButton.Click += AuthButton_Click;

            _cartButton = new Button
            {
                Text = "Заказ (0)",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(795, 44),
                Size = new Size(110, 32),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            _cartButton.FlatAppearance.BorderSize = 0;
            _cartButton.Click += CartButton_Click;

            _ordersButton = new Button
            {
                Text = "Заказы",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(680, 44),
                Size = new Size(105, 32),
                BackColor = AppConfig.MainBackground,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            _ordersButton.FlatAppearance.BorderSize = 1;
            _ordersButton.Click += OrdersButton_Click;

            headerPanel.Controls.Add(logoBox);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(_userLabel);
            headerPanel.Controls.Add(_authButton);
            headerPanel.Controls.Add(_cartButton);
            headerPanel.Controls.Add(_ordersButton);

            _filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = AppConfig.MainBackground,
                Padding = new Padding(15, 10, 15, 5),
                Visible = false
            };

            var searchLabel = new Label
            {
                Text = "Поиск:",
                Location = new Point(15, 16),
                AutoSize = true
            };

            _searchTextBox = new TextBox
            {
                Location = new Point(72, 12),
                Width = 265,
                PlaceholderText = "Наименование или описание..."
            };
            _searchTextBox.TextChanged += (s, e) => RenderCatalog();

            var catLabel = new Label
            {
                Text = "Категория:",
                Location = new Point(360, 16),
                AutoSize = true
            };

            _categoryComboBox = new ComboBox
            {
                Location = new Point(445, 12),
                Width = 210,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _categoryComboBox.SelectedIndexChanged += (s, e) => RenderCatalog();

            var sortLabel = new Label
            {
                Text = "Сортировка:",
                Location = new Point(680, 16),
                AutoSize = true
            };

            _sortComboBox = new ComboBox
            {
                Location = new Point(775, 12),
                Width = 235,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _sortComboBox.Items.AddRange(new object[]
            {
                "Без сортировки",
                "По возрастанию цены",
                "По убыванию цены"
            });
            _sortComboBox.SelectedIndex = 0;
            _sortComboBox.SelectedIndexChanged += (s, e) => RenderCatalog();

            _filterPanel.Controls.Add(searchLabel);
            _filterPanel.Controls.Add(_searchTextBox);
            _filterPanel.Controls.Add(catLabel);
            _filterPanel.Controls.Add(_categoryComboBox);
            _filterPanel.Controls.Add(sortLabel);
            _filterPanel.Controls.Add(_sortComboBox);

            _catalogPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = AppConfig.MainBackground,
                Padding = new Padding(15)
            };
            _catalogPanel.SizeChanged += CatalogPanel_SizeChanged;

            Controls.Add(_catalogPanel);
            Controls.Add(_filterPanel);
            Controls.Add(headerPanel);
        }

        private void CatalogPanel_SizeChanged(object? sender, EventArgs e)
        {
            int targetWidth = Math.Max(840, _catalogPanel.ClientSize.Width - 45);
            foreach (Control ctrl in _catalogPanel.Controls)
            {
                ctrl.Width = targetWidth;
            }
        }

        private void LoadInitialData()
        {
            try
            {
                _categoryComboBox.Items.Clear();
                _categoryComboBox.Items.Add("Все категории");
                foreach (string category in _db.GetCategories())
                {
                    _categoryComboBox.Items.Add(category);
                }

                _categoryComboBox.SelectedIndex = 0;
                ReloadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить каталог из базы данных. Ошибка: {ex.Message}.",
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ReloadProducts()
        {
            try
            {
                _allProducts = _db.GetProducts();
                RenderCatalog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при обновлении списка товаров: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateAuthControls()
        {
            bool isAuthorized = _currentUser != null;

            _userLabel.Text = isAuthorized ? _currentUser!.FullName : "Гость";
            _authButton.Text = isAuthorized ? "Выйти" : "Войти";
            _filterPanel.Visible = isAuthorized;
            _cartButton.Visible = isAuthorized;
            _ordersButton.Visible = isAuthorized && _currentUser!.CanManageOrders;

            if (!isAuthorized)
            {
                _cart.Clear();
                _searchTextBox.Text = string.Empty;
                if (_categoryComboBox.Items.Count > 0)
                {
                    _categoryComboBox.SelectedIndex = 0;
                }

                _sortComboBox.SelectedIndex = 0;
            }

            UpdateCartButtonText();
        }

        private void UpdateCartButtonText()
        {
            _cartButton.Text = $"Заказ ({_cart.Count})";
        }

        private void RenderCatalog()
        {
            _catalogPanel.SuspendLayout();
            _catalogPanel.Controls.Clear();

            IEnumerable<Product> query = _allProducts;

            if (_currentUser != null)
            {
                string search = _searchTextBox.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(p =>
                        p.ProductName.ToLower().Contains(search) ||
                        p.Description.ToLower().Contains(search));
                }

                string? selectedCategory = _categoryComboBox.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Все категории")
                {
                    query = query.Where(p => p.CategoryName == selectedCategory);
                }

                if (_sortComboBox.SelectedIndex == 1)
                {
                    query = query.OrderBy(p => p.FinalPrice);
                }
                else if (_sortComboBox.SelectedIndex == 2)
                {
                    query = query.OrderByDescending(p => p.FinalPrice);
                }
            }

            int cardWidth = Math.Max(840, _catalogPanel.ClientSize.Width - 45);
            foreach (Product product in query)
            {
                _catalogPanel.Controls.Add(CreateProductCard(product, cardWidth));
            }

            _catalogPanel.ResumeLayout();
        }

        private Panel CreateProductCard(Product product, int cardWidth)
        {
            Color cardBg = product.TotalQuantity <= 3
                ? AppConfig.LowStockColor
                : AppConfig.MainBackground;

            var card = new Panel
            {
                Width = cardWidth,
                Height = 148,
                BackColor = cardBg,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 12),
                Cursor = _currentUser != null ? Cursors.Hand : Cursors.Default
            };

            var pictureBox = new PictureBox
            {
                Location = new Point(12, 12),
                Size = new Size(122, 122),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                Image = AppConfig.LoadImageOrPlaceholder(product.ImageFile)
            };

            int textWidth = cardWidth - 340;

            var titleLabel = new Label
            {
                Text = $"{product.ManufacturerName} | {product.ProductName}",
                Font = AppConfig.BoldFont,
                Location = new Point(150, 12),
                Size = new Size(textWidth, 24),
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var categoryLabel = new Label
            {
                Text = $"Категория: {product.CategoryName}",
                Location = new Point(150, 40),
                Size = new Size(textWidth, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var quantityLabel = new Label
            {
                Text = $"Количество: {product.QuantityLabel}",
                Location = new Point(150, 64),
                Size = new Size(textWidth, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var compositionLabel = new Label
            {
                Text = $"Состав: {product.Composition}",
                Location = new Point(150, 88),
                Size = new Size(textWidth, 46),
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var priceLabel = new Label
            {
                Text = $"{product.FinalPrice:N2} руб.",
                Font = new Font("Calibri", 14F, FontStyle.Bold),
                Location = new Point(cardWidth - 180, 52),
                Size = new Size(165, 36),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            card.Controls.Add(pictureBox);
            card.Controls.Add(titleLabel);
            card.Controls.Add(categoryLabel);
            card.Controls.Add(quantityLabel);
            card.Controls.Add(compositionLabel);
            card.Controls.Add(priceLabel);

            EventHandler openProduct = (s, e) => OpenProductDetails(product);
            card.Click += openProduct;
            foreach (Control ctrl in card.Controls)
            {
                ctrl.Click += openProduct;
            }

            return card;
        }

        private void OpenProductDetails(Product product)
        {
            if (_currentUser == null)
            {
                MessageBox.Show(
                    "Для просмотра подробных данных и оформления заказа войдите в систему с помощью кнопки «Войти».",
                    "Требуется авторизация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var detailsForm = new ProductDetailsForm(product, _cart);
            detailsForm.ShowDialog(this);
            UpdateCartButtonText();
        }

        private void AuthButton_Click(object? sender, EventArgs e)
        {
            if (_currentUser != null)
            {
                _currentUser = null;
                UpdateAuthControls();
                RenderCatalog();
                return;
            }

            using var loginForm = new LoginForm();
            if (loginForm.ShowDialog(this) == DialogResult.OK && loginForm.AuthenticatedUser != null)
            {
                _currentUser = loginForm.AuthenticatedUser;
                UpdateAuthControls();
                RenderCatalog();
            }
        }

        private void CartButton_Click(object? sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                return;
            }

            using var cartForm = new CartForm(_currentUser, _cart);
            cartForm.ShowDialog(this);
            UpdateCartButtonText();

            if (cartForm.OrderConfirmed)
            {
                ReloadProducts();
            }
        }

        private void OrdersButton_Click(object? sender, EventArgs e)
        {
            if (_currentUser == null || !_currentUser.CanManageOrders)
            {
                return;
            }

            using var ordersForm = new OrdersForm(_currentUser);
            ordersForm.ShowDialog(this);

            if (ordersForm.DataChanged)
            {
                ReloadProducts();
            }
        }
    }
}
