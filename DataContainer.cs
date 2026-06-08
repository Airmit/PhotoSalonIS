using PhotoSalonIS.Models;
using System.Collections.Generic;
using System.Windows.Controls;

namespace PhotoSalonIS
{
    public class DataContainer
    {
        public List<Service> Services { get; set; } = new();
        public List<Client> Clients { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }
}