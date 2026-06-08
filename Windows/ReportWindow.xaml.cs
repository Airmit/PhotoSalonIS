using Microsoft.Win32;
using PhotoSalonIS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PhotoSalonIS.Windows
{
    public partial class ReportWindow : Window
    {
        private readonly DataRepository _repo;
        private List<OrderReportItem> _currentReport = new();

        public ReportWindow(DataRepository repo)
        {
            InitializeComponent();
            _repo = repo;

            // По умолчанию выбираем "Сегодня"
            cbPeriod.SelectedIndex = 0;

            var allClients = new List<Client>
    {
        new Client { Id = 0, FullName = "Все клиенты" }
    };
            allClients.AddRange(_repo.Clients);

            cbClientFilterReport.ItemsSource = allClients;
            cbClientFilterReport.SelectedIndex = 0;
        }

        private void CbPeriod_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (pnlCustomDates == null) return;

            var selected = (cbPeriod.SelectedItem as ComboBoxItem)?.Tag?.ToString();

            pnlCustomDates.Visibility = (selected == "Custom")
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            DateTime from, to;

            var selectedTag = (cbPeriod.SelectedItem as ComboBoxItem)?.Tag?.ToString();

            switch (selectedTag)
            {
                case "Today":
                    from = DateTime.Today;
                    to = DateTime.Today.AddDays(1).AddSeconds(-1);
                    break;

                case "Week":
                    from = DateTime.Today.AddDays(-6);
                    to = DateTime.Today.AddDays(1).AddSeconds(-1);
                    break;

                case "Month":
                    from = DateTime.Today.AddDays(-29);
                    to = DateTime.Today.AddDays(1).AddSeconds(-1);
                    break;

                case "Custom":
                    if (dpFrom.SelectedDate == null || dpTo.SelectedDate == null)
                    {
                        MessageBox.Show("Выберите обе даты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    from = dpFrom.SelectedDate.Value.Date;
                    to = dpTo.SelectedDate.Value.Date.AddDays(1).AddSeconds(-1);
                    break;

                default:
                    from = DateTime.Today;
                    to = DateTime.Today.AddDays(1).AddSeconds(-1);
                    break;
            }

            // Получаем данные
            _currentReport = _repo.GetReportItems(from, to);

            // === ФИЛЬТР ПО КЛИЕНТУ ===
            var selectedClient = cbClientFilterReport.SelectedItem as Client;
            if (selectedClient != null && selectedClient.Id != 0)
            {
                _currentReport = _currentReport
                    .Where(r => r.ClientName == selectedClient.FullName)
                    .ToList();
            }

            // Отображаем
            dgReport.ItemsSource = _currentReport;

            // Обновляем информацию о периоде
            string periodText = selectedTag switch
            {
                "Today" => "Сегодня",
                "Week" => "Последние 7 дней",
                "Month" => "Последние 30 дней",
                "Custom" => $"с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}",
                _ => ""
            };

            string clientText = (selectedClient != null && selectedClient.Id != 0)
                ? $" | Клиент: {selectedClient.FullName}"
                : "";

            tbPeriodInfo.Text = $"Период: {periodText}{clientText}  |  Всего позиций: {_currentReport.Count}";

            // Считаем итог
            decimal total = _currentReport.Sum(x => x.Subtotal);
            tbTotal.Text = $"{total:N0} ₽";
        }

        private void BtnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            if (_currentReport == null || _currentReport.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = $"Отчёт_фотосалон_{DateTime.Now:yyyy-MM-dd}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var sb = new System.Text.StringBuilder();

                    // Заголовок
                    sb.AppendLine("Дата и время;Клиент;Услуга;Количество;Цена;Сумма");

                    foreach (var item in _currentReport)
                    {
                        // Используем кавычки вокруг даты, чтобы Excel лучше понимал
                        sb.AppendLine($"\"{item.OrderDate:dd.MM.yyyy HH:mm}\";{item.ClientName};{item.ServiceName};{item.Quantity};{item.Price};{item.Subtotal}");
                    }

                    System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString(), System.Text.Encoding.UTF8);
                    MessageBox.Show("Отчёт успешно сохранён!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (dgReport.Items.Count == 0)
            {
                MessageBox.Show("Нет данных для печати!", "Внимание");
                return;
            }

            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                printDialog.PrintVisual(dgReport, "Отчёт по заказам фотосалона");
            }
        }
    }
}