using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ1
{
    public abstract class Device
    {
        public string Name;
        public bool IsConnected = true;

        public Device(string name)
        {
            Name = name;
        }
        public abstract void Info();
    }

    public class Light : Device, ISwitchable
    {
        public bool IsOn { get; set; }
        public Light(string Name) : base(Name) { }

        public void TurnOn()
        {
            if (IsConnected)
            {
                IsOn = true;
                Console.WriteLine($"Девайс '{Name}' подключен");
            }
            else { throw new NotConnected($"Девайс '{Name}'  не подключен"); }
        }
        public override void Info()
        {
            if (IsOn) { Console.WriteLine($"Девайс '{Name}' работает"); }

            else { Console.WriteLine($"Девайс '{Name}' отключен"); }
        }
        public void TurnOff()
        {
            if (IsConnected)
            {
                IsOn = false;
                Console.WriteLine($"Девайс '{Name}' выключен");
            }
        }
    }
    public class Heater : Device, ISwitchable
    {
        public bool IsOn { get; set; }

        public Heater(string name) : base(name) { }

        public void TurnOn()
        {
            if (IsConnected)
            {
                IsOn = true;
                Console.WriteLine($"Девайс '{Name}' подключен");
            }
            else { throw new NotConnected($"Девайс '{Name}' не подключен"); }
        }
        public override void Info()
        {
            if (IsOn) { Console.WriteLine($"Девайс '{Name}' работает"); }

            else { Console.WriteLine($"Девайс '{Name}' отключен"); }
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine($"Девайс '{Name}' выключен");
        }
    }

    public class Alarm : Device, ISwitchable
    {
        public bool IsOn { get; set; }

        public Alarm(string name) : base(name) { }

        public void TurnOn()
        {
            if (IsConnected)
            {
                IsOn = true;
                Console.WriteLine($"Девайс '{Name}' подключен");
            }
            else { throw new NotConnected($"Девайс '{Name}' не подключен"); }
        }
        public override void Info()
        {
            if (IsOn) { Console.WriteLine($"Девайс '{Name}' работает"); }

            else { Console.WriteLine($"Девайс '{Name}' отключен"); }
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine($"Девайс '{Name}' выключен");
        }
    }

    public class MotionSensor : Device, ISensor
    {
        private bool Motion = false;

        public MotionSensor(string name) : base(name) { }

        public void Triggered()
        {
            if (IsConnected)
            {
                Motion = true;
                Console.WriteLine($"{Name} подключен");
            }
            else { throw new NotConnected($"Девайс '{Name}' не подключен"); }
        }
        public override void Info()
        {
            if (Motion) { Console.WriteLine($"Девайс '{Name}' засек движение"); }
            else { Console.WriteLine($"Девайс '{Name}' не замечает активностей"); }


        }
    }
}
