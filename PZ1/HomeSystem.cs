using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ1
{
    public class HomeSystem
    {
        public List<Device> devices = new List<Device>();

        public void AddDevice(Device device)
        {
            devices.Add(device);
            Console.WriteLine($"Устройство '{device.Name}' добавлен в список");
        }
        public void RemoveDevice(Device device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"Устройство '{device.Name}' удален из списка");
            }
            else
            {
                Console.WriteLine($"В списке девайсов не нашлось устройства '{device.Name}'");
            }
        }
        public void AllDevices()
        {
            Console.WriteLine("Список всех девайсов: ");
            foreach (Device device in devices)
            {
                Console.WriteLine(device.Name);
            }
        }
        public void SortDevices()
        {
            var sorted = devices.OrderBy(d => d.GetType().Name);
            Console.WriteLine("Устройства по типу:");
            foreach (var device in sorted)
            {
                Console.WriteLine($"{device.GetType().Name}: {device.Name}");
            }
        }
    }
}
