using ChudoObuv.Data;
using ChudoObuv.Models;

namespace ChudoObuv.Forms
{
    public class LoginForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private TextBox _loginTextBox = null!;
        private Button _loginButton = null!;
        private Button _backButton = null!;

        public User? AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "Чудо Обувь — Авторизация";
            Size = new Size(410, 215);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = AppConfig.MainBackground;
            Font = AppConfig.MainFont;

            Icon? icon = AppConfig.GetAppIcon();
            if (icon != null)
            {
                Icon = icon;
            }

            var promptLabel = new Label
            {
                Text = "Введите логин пользователя (без пароля):",
                Location = new Point(25, 22),
                AutoSize = true
            };

            _loginTextBox = new TextBox
            {
                Location = new Point(25, 52),
                Width = 340,
                PlaceholderText = "Например: isivanov"
            };
            _loginTextBox.KeyPress += LoginTextBox_KeyPress;

            _loginButton = new Button
            {
                Text = "Войти",
                Location = new Point(170, 108),
                Size = new Size(92, 35),
                BackColor = AppConfig.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _loginButton.FlatAppearance.BorderSize = 0;
            _loginButton.Click += LoginButton_Click;

            _backButton = new Button
            {
                Text = "Назад",
                Location = new Point(273, 108),
                Size = new Size(92, 35),
                BackColor = AppConfig.SecondaryBackground,
                FlatStyle = FlatStyle.Flat
            };
            _backButton.FlatAppearance.BorderSize = 0;
            _backButton.Click += (s, e) => Close();

            Controls.Add(promptLabel);
            Controls.Add(_loginTextBox);
            Controls.Add(_loginButton);
            Controls.Add(_backButton);

            AcceptButton = _loginButton;
        }

        private void LoginTextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            bool isAllowed = char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == '_' || e.KeyChar == '.' || e.KeyChar == '-';
            if (!isAllowed)
            {
                e.Handled = true;
                MessageBox.Show(
                    "Логин может содержать только буквы, цифры и символы '_', '.', '-'. Удалите недопустимые символы и повторите ввод.",
                    "Некорректный ввод",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            string login = _loginTextBox.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show(
                    "Поле логина не заполнено. Введите логин из списка пользователей системы и нажмите «Войти».",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                _loginTextBox.Focus();
                return;
            }

            try
            {
                User? user = _db.AuthenticateByLogin(login);
                if (user == null)
                {
                    MessageBox.Show(
                        $"Пользователь с логином «{login}» не найден. Проверьте раскладку клавиатуры, исправьте логин и повторите попытку.",
                        "Ошибка авторизации",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    _loginTextBox.SelectAll();
                    _loginTextBox.Focus();
                    return;
                }

                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось выполнить вход из-за ошибки подключения к базе данных.Детали: {ex.Message}Проверьте работу SQL Server и строку подключения в AppConfig.cs.",
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
