using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Forms
{
    public class ProductDetailsForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly Product _product;
        private readonly List<CartItem> _cart;

        private ComboBox _sizeComboBox = null!;
        private NumericUpDown _quantityNumeric = null!;
        private Button _addButton = null!;
        private Label _sizeRangeLabel = null!;
        private Label _availabilityNoteLabel = null!;

        public ProductDetailsForm(Product product, List<CartItem> cart)
        {
            _product = product;
            _cart = cart;
            InitializeComponents();
            LoadStockData();
        }

        private void InitializeComponents()
        {
            Text = $"Чудо Обувь — {_product.ProductName}";
            Size = new Size(780, 580);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = AppConfig.MainBackground;
            Font = AppConfig.MainFont;

            Icon? icon = AppConfig.GetAppIcon();
            if (icon != null)
            {
                Icon = icon;
            }

            var pictureBox = new PictureBox
            {
                Location = new Point(25, 25),
                Size = new Size(240, 240),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                Image = AppConfig.LoadImageOrPlaceholder(_product.ImageFile)
            };

            var infoPanel = new Panel
            {
                Location = new Point(285, 25),
                Size = new Size(455, 345),
                AutoScroll = true
            };

            int y = 0;
            AddInfoLabel(infoPanel, $"{_product.ManufacturerName} | {_product.ProductName}", ref y, AppConfig.HeaderFont);
            AddInfoLabel(infoPanel, $"Категория: {_product.CategoryName} ({_product.SubcategoryName})", ref y, AppConfig.MainFont);

            string priceText = _product.HasDiscount
                ? $"Цена со скидкой 25%: {_product.FinalPrice:N2} руб. (базовая: {_product.BasePrice:N2} руб.)"
                : $"Цена: {_product.FinalPrice:N2} руб.";
            AddInfoLabel(infoPanel, priceText, ref y, AppConfig.BoldFont);

            AddInfoLabel(infoPanel, $"Состав: {_product.Composition}", ref y, AppConfig.MainFont);
            AddInfoLabel(infoPanel, $"Описание: {_product.Description}", ref y, AppConfig.MainFont);

            _sizeRangeLabel = new Label
            {
                Location = new Point(0, y + 6),
                MaximumSize = new Size(430, 0),
                AutoSize = true
            };
            infoPanel.Controls.Add(_sizeRangeLabel);

            var orderGroup = new Panel
            {
                Location = new Point(25, 390),
                Size = new Size(715, 130),
                BackColor = AppConfig.SecondaryBackground
            };

            var selectSizeLabel = new Label
            {
                Text = "Доступные размеры:",
                Location = new Point(15, 20),
                AutoSize = true
            };

            _sizeComboBox = new ComboBox
            {
                Location = new Point(175, 16),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _sizeComboBox.SelectedIndexChanged += SizeComboBox_SelectedIndexChanged;

            var qtyLabel = new Label
            {
                Text = "Количество:",
                Location = new Point(415, 20),
                AutoSize = true
            };

            _quantityNumeric = new NumericUpDown
            {
                Location = new Point(515, 16),
                Width = 85,
                Minimum = 1,
                Maximum = 1,
                Value = 1
            };

            _availabilityNoteLabel = new Label
            {
                Location = new Point(15, 52),
                AutoSize = true,
                ForeColor = Color.DarkSlateGray
            };

            _addButton = new Button
            {
                Text = "Добавить в заказ",
                Location = new Point(15, 82),
                Size = new Size(175, 36),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _addButton.FlatAppearance.BorderSize = 0;
            _addButton.Click += AddButton_Click;

            var backButton = new Button
            {
                Text = "Назад",
                Location = new Point(595, 82),
                Size = new Size(105, 36),
                BackColor = AppConfig.MainBackground,
                FlatStyle = FlatStyle.Flat
            };
            backButton.FlatAppearance.BorderSize = 1;
            backButton.Click += (s, e) => Close();

            orderGroup.Controls.Add(selectSizeLabel);
            orderGroup.Controls.Add(_sizeComboBox);
            orderGroup.Controls.Add(qtyLabel);
            orderGroup.Controls.Add(_quantityNumeric);
            orderGroup.Controls.Add(_availabilityNoteLabel);
            orderGroup.Controls.Add(_addButton);
            orderGroup.Controls.Add(backButton);

            Controls.Add(pictureBox);
            Controls.Add(infoPanel);
            Controls.Add(orderGroup);
        }

        private void AddInfoLabel(Panel panel, string text, ref int y, Font font)
        {
            var label = new Label
            {
                Text = text,
                Font = font,
                Location = new Point(0, y),
                MaximumSize = new Size(430, 0),
                AutoSize = true
            };
            panel.Controls.Add(label);
            y += label.PreferredHeight + 8;
        }

        private void LoadStockData()
        {
            try
            {
                List<StockItem> allSizes = _db.GetStockItemsByProduct(_product.ProductId);
                string rangeText = allSizes.Count > 0
                    ? string.Join(", ", allSizes.Select(s => s.SizeValue.ToString("0.#")))
                    : "нет данных";
                _sizeRangeLabel.Text = $"Размерный ряд: {rangeText}";

                List<StockItem> available = allSizes.Where(s => s.Quantity > 0).ToList();
                _sizeComboBox.DataSource = available;

                if (available.Count == 0)
                {
                    _addButton.Enabled = false;
                    _quantityNumeric.Enabled = false;
                    _availabilityNoteLabel.Text = "Нет доступных размеров для заказа. Нажмите «Назад» для выбора другой модели.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке размеров товара: {ex.Message}",
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SizeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_sizeComboBox.SelectedItem is not StockItem selected)
            {
                return;
            }

            CartItem? inCart = _cart.FirstOrDefault(c => c.StockItemId == selected.StockItemId);
            int alreadyAdded = inCart?.Quantity ?? 0;
            int remaining = selected.Quantity - alreadyAdded;

            if (remaining <= 0)
            {
                _quantityNumeric.Enabled = false;
                _addButton.Enabled = false;
                _availabilityNoteLabel.Text = $"Все доступные пары ({selected.Quantity}) этого размера уже добавлены в заказ.";
            }
            else
            {
                _quantityNumeric.Enabled = true;
                _addButton.Enabled = true;
                _quantityNumeric.Maximum = remaining;
                _quantityNumeric.Value = 1;
                _availabilityNoteLabel.Text = alreadyAdded > 0
                    ? $"В текущем заказе уже {alreadyAdded} пар. Можно добавить еще до {remaining}."
                    : $"Доступно для добавления: {remaining} пар.";
            }
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            if (_sizeComboBox.SelectedItem is not StockItem selected)
            {
                MessageBox.Show(
                    "Выберите доступный размер обуви из выпадающего списка.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int requestedQty = (int)_quantityNumeric.Value;
            CartItem? existing = _cart.FirstOrDefault(c => c.StockItemId == selected.StockItemId);

            if (existing != null)
            {
                if (existing.Quantity + requestedQty > selected.Quantity)
                {
                    MessageBox.Show(
                        $"Нельзя добавить больше {selected.Quantity} пар выбранного размера. Уменьшите количество и повторите попытку.",
                        "Превышение остатка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                existing.Quantity += requestedQty;
            }
            else
            {
                _cart.Add(new CartItem
                {
                    StockItemId = selected.StockItemId,
                    ProductId = _product.ProductId,
                    ProductName = _product.ProductName,
                    ManufacturerName = _product.ManufacturerName,
                    SizeValue = selected.SizeValue,
                    Quantity = requestedQty,
                    MaxAvailable = selected.Quantity,
                    UnitPrice = _product.FinalPrice
                });
            }

            MessageBox.Show(
                $"Позиция «{_product.ProductName}» (размер {selected.SizeValue:0.#}, {requestedQty} шт.) добавлена в заказ.",
                "Добавлено в заказ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
