using System.Windows;
using PhotoSalonIS.Models;

namespace PhotoSalonIS.Windows
{
    public partial class AddEditServiceWindow : Window
    {
        private readonly DataRepository _repo;
        private readonly Service? _service;

        public AddEditServiceWindow(DataRepository repo, Service? service = null)
        {
            InitializeComponent();
            _repo = repo;
            _service = service;

            if (_service != null)
            {
                Title = "Редактировать услугу";
                txtName.Text = _service.Name;
                txtPrice.Text = _service.Price.ToString();
                txtDescription.Text = _service.Description;
            }
            else
            {
                Title = "Новая услуга";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название услуги!", "Ошибка");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка");
                return;
            }

            if (_service == null)
            {
                // Добавление новой
                var newService = new Service
                {
                    Id = _repo.GetNextServiceId(),
                    Name = txtName.Text.Trim(),
                    Price = price,
                    Description = txtDescription.Text.Trim()
                };
                _repo.Services.Add(newService);
            }
            else
            {
                // Редактирование
                _service.Name = txtName.Text.Trim();
                _service.Price = price;
                _service.Description = txtDescription.Text.Trim();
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