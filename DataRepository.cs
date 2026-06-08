using PhotoSalonIS.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace PhotoSalonIS
{
    public class DataRepository
    {
        private const string DataFile = "data.json";

        public ObservableCollection<Service> Services { get; private set; } = new();
        public ObservableCollection<Client> Clients { get; private set; } = new();
        public ObservableCollection<Order> Orders { get; private set; } = new();

        public DataRepository()
        {
            LoadData();
        }

        private void LoadData()
        {
            if (File.Exists(DataFile))
            {
                try
                {
                    string json = File.ReadAllText(DataFile);

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        WriteIndented = true
                    };

                    var data = JsonSerializer.Deserialize<DataContainer>(json, options);

                    if (data != null)
                    {
                        Services = new ObservableCollection<Service>(data.Services ?? new());
                        Clients = new ObservableCollection<Client>(data.Clients ?? new());
                        Orders = new ObservableCollection<Order>(data.Orders ?? new());

                        foreach (var order in Orders)
                        {
                            if (order.Items == null)
                                order.Items = new List<OrderItem>();

                            order.CalculateTotal();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            // Демо-данные
            if (!Services.Any())
            {
                Services.Add(new Service { Id = 1, Name = "Печать фото 10×15", Price = 25, Description = "Глянцевая" });
                Services.Add(new Service { Id = 2, Name = "Печать фото 15×20", Price = 45, Description = "Глянцевая" });
                Services.Add(new Service { Id = 3, Name = "Обработка фотографий", Price = 150, Description = "Ретушь" });
            }
        }

        public void SaveData()
        {
            try
            {
                var data = new DataContainer
                {
                    Services = Services.ToList(),
                    Clients = Clients.ToList(),
                    Orders = Orders.ToList()
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    PropertyNameCaseInsensitive = true
                };

                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(DataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения данных:\n" + ex.Message);
            }
        }

        // Авто-инкремент ID
        public int GetNextServiceId() => Services.Any() ? Services.Max(s => s.Id) + 1 : 1;
        public int GetNextClientId() => Clients.Any() ? Clients.Max(c => c.Id) + 1 : 1;
        public int GetNextOrderId() => Orders.Any() ? Orders.Max(o => o.Id) + 1 : 1;

        /// <summary>
        /// Возвращает плоский список позиций заказов за указанный период
        /// </summary>
        public List<OrderReportItem> GetReportItems(DateTime from, DateTime to)
        {
            var report = new List<OrderReportItem>();

            var filteredOrders = Orders
                .Where(o => o.OrderDate >= from && o.OrderDate <= to)
                .OrderBy(o => o.OrderDate);

            foreach (var order in filteredOrders)
            {
                foreach (var item in order.Items)
                {
                    report.Add(new OrderReportItem
                    {
                        OrderDate = order.OrderDate,
                        ClientName = order.ClientName,
                        ServiceName = item.ServiceName,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Subtotal = item.Subtotal
                    });
                }
            }

            return report;
        }
    }
}