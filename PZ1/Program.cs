using System;
using System.Collections.Generic;
using System.Linq;
using PZ1;

class Program
{
    static void Main()
    {
        HomeSystem home = new HomeSystem();

        Light light = new Light("Люстра");
        Light light1 = new Light("Лампа");
        Heater heater = new Heater("Отопление");
        Heater heater1 = new Heater("Обогреватель");
        Alarm alarm = new Alarm("Сигнализация");
        Alarm alarm1 = new Alarm("Блокировка компьютера");
        MotionSensor motion = new MotionSensor("Датчик движения");

        home.AddDevice(light);
        home.AddDevice(heater);
        home.AddDevice(alarm);
        home.AddDevice(motion);
        home.AddDevice(alarm1);
        home.AddDevice(light1);
        home.AddDevice(heater1);

        Console.WriteLine();

        light.TurnOn();
        heater.TurnOn();
        alarm.TurnOn();
        alarm1.TurnOn();
        heater1.TurnOn();
        light1.TurnOn();
        motion.Triggered();

        Console.WriteLine();

        motion.Info();

        light1.TurnOff();
        heater1.TurnOff();
        alarm1.TurnOff();

        Console.WriteLine();

        light.Info();
        heater.Info();
        alarm.Info();
        alarm1.Info();

        Console.WriteLine();
        home.SortDevices();
        Console.WriteLine();
        home.RemoveDevice(light);
        home.RemoveDevice(light);
        home.RemoveDevice(heater);
        Console.WriteLine();
        home.AllDevices();
    }
}