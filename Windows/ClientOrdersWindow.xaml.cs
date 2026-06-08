using PhotoSalonIS.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace PhotoSalonIS.Windows
{
    public partial class ClientOrdersWindow : Window
    {
        public ClientOrdersWindow(Client client, List<Order> orders)
        {
            InitializeComponent();

            tbClientName.Text = client.FullName;
            tbClientInfo.Text = $"{client.Phone}   •   {client.Email}";

            lvClientOrders.ItemsSource = orders;

            // Итоги
            tbTotalOrders.Text = orders.Count.ToString();
            tbTotalSum.Text = $"{orders.Sum(o => o.Total):N0} ₽";
        }
    }
}