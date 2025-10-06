using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ1
{
    class NotConnected : Exception
    {
        public NotConnected(string message) : base(message) { }
    }
    public interface ISwitchable
    {
        void TurnOn();
        void TurnOff();
        bool IsOn { get; }
    }
    public interface ISensor
    {
        void Triggered();
    }
}
