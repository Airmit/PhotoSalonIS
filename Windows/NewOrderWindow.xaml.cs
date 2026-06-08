using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PhotoSalonIS.Models;

namespace PhotoSalonIS.Windows
{
    public partial class NewOrderWindow : Window
    {
        private readonly DataRepository _repo;
        private readonly List<ServiceOrderItem> _orderItems = new();

        public NewOrderWindow(DataRepository repo)
        {
            InitializeComponent();
            _repo = repo;

            // Заполняем клиентов
            cbClients.ItemsSource = _repo.Clients;
            if (_repo.Clients.Any())
                cbClients.SelectedIndex = 0;

            // Подготавливаем список услуг
            _orderItems = _repo.Services.Select(s => new ServiceOrderItem
            {
                ServiceId = s.Id,
                Name = s.Name,
                Price = s.Price,
                Quantity = 0
            }).ToList();

            dgServices.ItemsSource = _orderItems;

            // Автоматический пересчёт итого при изменении количества
            dgServices.CellEditEnding += DgServices_CellEditEnding;
        }

        // ================== ПЕРЕСЧЁТ ИТОГО ==================
        private void DgServices_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.Column?.Header?.ToString() == "Количество")
            {
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            decimal total = _orderItems.Sum(x => x.Quantity * x.Price);
            txtTotal.Text = $"Итого: {total:N0} ₽";
        }

        // ================== КНОПКИ ==================
        private void BtnNewClient_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddEditClientWindow(_repo);
            if (win.ShowDialog() == true)
            {
                cbClients.ItemsSource = null;
                cbClients.ItemsSource = _repo.Clients;
                if (_repo.Clients.Any())
                    cbClients.SelectedIndex = cbClients.Items.Count - 1;
            }
        }

        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cbClients.SelectedItem is not Client selectedClient)
            {
                MessageBox.Show("Выберите клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedItems = _orderItems.Where(i => i.Quantity > 0).ToList();
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну услугу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var order = new Order
            {
                Id = _repo.GetNextOrderId(),
                ClientId = selectedClient.Id,
                ClientName = selectedClient.FullName,
                OrderDate = DateTime.Now,
                Status = "Новый"
            };

            foreach (var item in selectedItems)
            {
                order.Items.Add(new OrderItem
                {
                    ServiceId = item.ServiceId,
                    ServiceName = item.Name,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            order.CalculateTotal();

            _repo.Orders.Add(order);
            _repo.SaveData();        // сразу сохраняем

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    // Вспомогательный класс для окна заказа
    public class ServiceOrderItem
    {
        public int ServiceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}