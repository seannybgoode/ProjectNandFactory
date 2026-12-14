using GodotPlugins.Game;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectNandFactory
{
    public class Pin
    {
        public String Name;
        public bool State
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
                OnStateChanged?.Invoke(State);
            }
        }

        public Action<bool> OnStateChanged;

        public void ConnectPin(Nand other)
        {
            other.OnStateChanged += (value) => State = value;
        }
    }
}
