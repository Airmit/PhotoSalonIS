using PhotoSalonIS.Controls;
using PhotoSalonIS.Models;
using PhotoSalonIS.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace PhotoSalonIS
{
    public partial class MainWindow : Window
    {
        private readonly DataRepository repo = new DataRepository();

        private ICollectionView servicesView;
        private ICollectionView clientsView;
        private ICollectionView ordersView;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            lvClients.ItemsSource = repo.Clients;
            lvOrders.ItemsSource = repo.Orders;

            icServices.ItemsSource = repo.Services;

            servicesView = CollectionViewSource.GetDefaultView(repo.Services);
            clientsView = CollectionViewSource.GetDefaultView(repo.Clients);
            ordersView = CollectionViewSource.GetDefaultView(repo.Orders);

            UpdateDashboard();

            var allClients = new List<Client>
            {
                new Client { Id = 0, FullName = "Все клиенты" }
            };
            allClients.AddRange(repo.Clients);

            cbClientFilter.ItemsSource = allClients;
            cbClientFilter.SelectedIndex = 0;

            AnalyticsControl.SetDataRepository(repo);
        }

        private void UpdateDashboard()
        {
            tbTotalOrders.Text = repo.Orders.Count.ToString();
            decimal total = repo.Orders.Sum(o => o.Total);
            tbTotalRevenue.Text = $"{total:N0} ₽";
        }

        // ================== ПОИСК ==================
        private void TxtSearchService_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (servicesView == null) return;
            servicesView.Filter = string.IsNullOrWhiteSpace(txtSearchService.Text) ? null :
                item => item is Service s && (s.Name.ToLower().Contains(txtSearchService.Text.ToLower()) ||
                                              (s.Description?.ToLower().Contains(txtSearchService.Text.ToLower()) ?? false));
        }

        private void TxtSearchClient_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (clientsView == null) return;
            clientsView.Filter = string.IsNullOrWhiteSpace(txtSearchClient.Text) ? null :
                item => item is Client c && (c.FullName.ToLower().Contains(txtSearchClient.Text.ToLower()) ||
                                             (c.Phone?.Contains(txtSearchClient.Text) ?? false) ||
                                             (c.Email?.ToLower().Contains(txtSearchClient.Text.ToLower()) ?? false));
        }

        // ================== КОНТЕКСТНОЕ МЕНЮ ==================
        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (sender is ListView listView && listView.SelectedItem == null)
            {
                e.Handled = true;
            }
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddEditServiceWindow(repo, null);
            if (win.ShowDialog() == true)
            {
                repo.SaveData();
            }
        }

        private void ServiceCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is Service service)
            {
                var win = new AddEditServiceWindow(repo, service);
                if (win.ShowDialog() == true)
                {
                    repo.SaveData();
                }
            }
        }

        // ================== КЛИЕНТЫ ==================
        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddEditClientWindow(repo, null);
            if (win.ShowDialog() == true)
            {
                repo.SaveData();
                UpdateDashboard();
            }
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            if (lvClients.SelectedItem is Client client)
            {
                var win = new AddEditClientWindow(repo, client);
                if (win.ShowDialog() == true)
                    repo.SaveData();
            }
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (lvClients.SelectedItem is Client client)
            {
                if (MessageBox.Show($"Удалить клиента «{client.FullName}»?", "Подтверждение",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    repo.Clients.Remove(client);
                    repo.SaveData();
                }
            }
        }

        // ================== ЗАКАЗЫ ==================
        private void NewOrder_Click(object sender, RoutedEventArgs e)
        {
            var win = new NewOrderWindow(repo);
            if (win.ShowDialog() == true)
            {
                repo.SaveData();
                UpdateDashboard();
                lvOrders.Items.Refresh();
            }
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (lvOrders.SelectedItem is Order order)
            {
                MessageBox.Show($"Редактирование заказа №{order.Id} будет добавлено позже.\n\nКлиент: {order.ClientName}",
                                "Информация");
            }
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (lvOrders.SelectedItem is Order order)
            {
                var result = MessageBox.Show($"Удалить заказ №{order.Id} от {order.OrderDate:dd.MM.yyyy}?\nСумма: {order.Total:N0} ₽",
                                             "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    repo.Orders.Remove(order);
                    repo.SaveData();
                    UpdateDashboard();
                }
            }
        }

        // ================== ФИЛЬТР ЗАКАЗОВ ==================
        private void CbClientFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ordersView == null || cbClientFilter.SelectedItem == null) return;

            var selectedClient = cbClientFilter.SelectedItem as Client;

            if (selectedClient == null || selectedClient.Id == 0)
            {
                ordersView.Filter = null;
            }
            else
            {
                ordersView.Filter = item =>
                {
                    if (item is Order order)
                        return order.ClientId == selectedClient.Id;
                    return false;
                };
            }
        }

        private void BtnResetClientFilter_Click(object sender, RoutedEventArgs e)
        {
            cbClientFilter.SelectedIndex = 0;
        }

        // ================== ОТЧЁТЫ ==================
        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            var win = new ReportWindow(repo);
            win.ShowDialog();
        }

        // ================== TOAST ==================
        public void ShowToast(string title, string message, ToastType type = ToastType.Success)
        {
            var toast = new ToastNotification(title, message, type);
            ToastContainer.Children.Add(toast);
            toast.Show();
        }

        // ================== АНАЛИТИКА ==================
        private void RefreshAnalytics_Click(object sender, RoutedEventArgs e)
        {
            if (AnalyticsControl != null)
            {
                AnalyticsControl.RefreshData();
            }
        }

        // ================== ПРОСМОТР ЗАКАЗОВ КЛИЕНТА ==================
        private void LvClients_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (lvClients.SelectedItem is Client selectedClient)
            {
                var clientOrders = repo.Orders
                    .Where(o => o.ClientId == selectedClient.Id)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                if (clientOrders.Count == 0)
                {
                    MessageBox.Show($"У клиента «{selectedClient.FullName}» пока нет заказов.", "Информация");
                    return;
                }

                var win = new ClientOrdersWindow(selectedClient, clientOrders);
                win.ShowDialog();
            }
        }

        // ================== КАСТОМНАЯ ЗАГОЛОВОЧНАЯ ПАНЕЛЬ ==================
        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // ================== НАВИГАЦИЯ С ГЛАВНОЙ ==================
        private void NavigateToServices_Click(object sender, RoutedEventArgs e)
        {
            MainTab.SelectedIndex = 1;
        }

        private void NavigateToClients_Click(object sender, RoutedEventArgs e)
        {
            MainTab.SelectedIndex = 2;
        }

        private void NavigateToAnalytics_Click(object sender, RoutedEventArgs e)
        {
            MainTab.SelectedIndex = 4;
        }
    }
}