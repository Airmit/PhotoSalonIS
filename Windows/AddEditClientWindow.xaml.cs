using PhotoSalonIS.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace PhotoSalonIS.Windows
{
    public partial class AddEditClientWindow : Window
    {
        private readonly DataRepository _repo;
        private readonly Client? _client;
        private bool _isFormatting = false;

        public AddEditClientWindow(DataRepository repo, Client? client = null)
        {
            InitializeComponent();
            _repo = repo;
            _client = client;

            if (_client != null)
            {
                Title = "Редактировать клиента";
                txtFullName.Text = _client.FullName;
                txtEmail.Text = _client.Email;
                txtPhone.Text = FormatPhoneNumber(_client.Phone ?? "");
            }
            else
            {
                Title = "Новый клиент";
                txtPhone.Text = "+7 (___) ___-__-__";
            }
        }

        /// <summary>
        /// Форматирует телефон в красивый вид +7 (XXX) XXX-XX-XX
        /// </summary>
        private string FormatPhoneNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "+7 (___) ___-__-__";

            var digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.Length > 0 && (digits[0] == '7' || digits[0] == '8'))
                digits = digits.Substring(1);

            if (digits.Length > 10)
                digits = digits.Substring(0, 10);

            if (digits.Length == 0)
                return "+7 (___) ___-__-__";

            string result = "+7";

            result += " (" + digits.Substring(0, Math.Min(3, digits.Length));
            if (digits.Length < 3) result += new string('_', 3 - digits.Length);
            result += ") ";

            if (digits.Length > 3)
            {
                result += digits.Substring(3, Math.Min(3, digits.Length - 3));
                if (digits.Length < 6) result += new string('_', 6 - digits.Length);
            }
            else
            {
                result += "___";
            }
            result += "-";

            if (digits.Length > 6)
            {
                result += digits.Substring(6, Math.Min(2, digits.Length - 6));
                if (digits.Length < 8) result += new string('_', 8 - digits.Length);
            }
            else
            {
                result += "__";
            }
            result += "-";

            if (digits.Length > 8)
            {
                result += digits.Substring(8, Math.Min(2, digits.Length - 8));
            }
            else
            {
                result += "__";
            }

            return result;
        }

        // ================== МАСКА ТЕЛЕФОНА ==================
        private void txtPhone_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void txtPhone_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (_isFormatting) return;

            _isFormatting = true;

            var textBox = sender as System.Windows.Controls.TextBox;
            if (textBox == null)
            {
                _isFormatting = false;
                return;
            }

            string formatted = FormatPhoneNumber(textBox.Text);
            int oldCaret = textBox.CaretIndex;

            textBox.Text = formatted;
            textBox.CaretIndex = Math.Min(formatted.Length, oldCaret + 1);

            _isFormatting = false;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }

            string phone = txtPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите номер телефона!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }

            string cleanPhone = Regex.Replace(phone, @"[^\d]", "");

            if (cleanPhone.Length < 10)
            {
                MessageBox.Show("Номер телефона слишком короткий!\nВведите минимум 10 цифр.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }

            string email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Введите email!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Введите корректный email!\nПример: example@mail.ru", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            string formattedPhone = txtPhone.Text.Trim();

            if (_client == null)
            {
                var newClient = new Client
                {
                    Id = _repo.GetNextClientId(),
                    FullName = txtFullName.Text.Trim(),
                    Phone = formattedPhone,
                    Email = email
                };
                _repo.Clients.Add(newClient);
            }
            else
            {
                _client.FullName = txtFullName.Text.Trim();
                _client.Phone = formattedPhone;
                _client.Email = email;
            }

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}