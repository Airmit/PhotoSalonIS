using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using PhotoSalonIS.Models;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace PhotoSalonIS.Controls
{
    public partial class AnalyticsControl : UserControl
    {
        private DataRepository _repo;

        public List<RevenueBarItem> RevenueData { get; set; } = new();
        public List<TopServiceItem> TopServices { get; set; } = new();

        public AnalyticsControl()
        {
            InitializeComponent();
        }

        // Метод для передачи репозитория извне
        public void SetDataRepository(DataRepository repo)
        {
            _repo = repo;
            Loaded += AnalyticsControl_Loaded;
        }

        private void AnalyticsControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (_repo != null)
            {
                LoadStatistics();
                LoadRevenueData();
                LoadTopServices();

                RevenueBars.ItemsSource = RevenueData;
                TopServicesBars.ItemsSource = TopServices;
            }
        }

        public void RefreshData()
        {
            if (_repo == null) return;

            LoadStatistics();
            LoadRevenueData();
            LoadTopServices();

            RevenueBars.ItemsSource = null;
            RevenueBars.ItemsSource = RevenueData;

            TopServicesBars.ItemsSource = null;
            TopServicesBars.ItemsSource = TopServices;
        }

        private void LoadStatistics()
        {
            var orders = _repo.Orders.ToList();
            var last30Days = orders.Where(o => o.OrderDate >= DateTime.Today.AddDays(-29)).ToList();

            decimal totalRevenue = orders.Sum(o => o.Total);
            int ordersCount = last30Days.Count;
            decimal averageCheck = ordersCount > 0 ? last30Days.Average(o => o.Total) : 0;

            tbTotalRevenue.Text = $"{totalRevenue:N0} ₽";
            tbOrdersCount.Text = ordersCount.ToString();
            tbAverageCheck.Text = $"{averageCheck:N0} ₽";
        }

        private void LoadRevenueData()
        {
            var orders = _repo.Orders
                .Where(o => o.OrderDate >= DateTime.Today.AddDays(-29))
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Revenue = g.Sum(o => o.Total) })
                .OrderBy(x => x.Date)
                .ToList();

            decimal maxRevenue = orders.Any() ? orders.Max(x => x.Revenue) : 1;

            RevenueData = orders.Select(x => new RevenueBarItem
            {
                Date = x.Date.ToString("dd.MM"),
                Revenue = x.Revenue,
                Percentage = (double)(x.Revenue / maxRevenue * 100)
            }).ToList();
        }

        private void LoadTopServices()
        {
            var serviceStats = _repo.Orders
                .SelectMany(o => o.Items)
                .GroupBy(i => i.ServiceName)
                .Select(g => new { Service = g.Key, Total = g.Sum(i => i.Subtotal) })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToList();

            decimal maxTotal = serviceStats.Any() ? serviceStats.Max(x => x.Total) : 1;

            TopServices = serviceStats.Select(x => new TopServiceItem
            {
                ServiceName = x.Service,
                Total = x.Total,
                Percentage = (double)(x.Total / maxTotal * 100)
            }).ToList();
        }
    }

    public class RevenueBarItem
    {
        public string Date { get; set; } = "";
        public decimal Revenue { get; set; }
        public double Percentage { get; set; }
    }

    public class TopServiceItem
    {
        public string ServiceName { get; set; } = "";
        public decimal Total { get; set; }
        public double Percentage { get; set; }
    }
}