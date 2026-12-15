using GodotPlugins.Game;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectNandFactory 
{
    public class Pin : ComponentBase
    {
        public String Name;
        public Guid id;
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

        public override Action<bool> OnStateChanged { get; set; }

        public Pin(string name)
        {
            id = Guid.NewGuid();
            Name = name;
            State = false;
        }

        public void ConnectPin(Nand other)
        {
            other.OnStateChanged += (value) => State = value;
        }
    }
}
