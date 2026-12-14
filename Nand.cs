using System;
using System;

namespace ProjectNandFactory
{
    public class Nand
    {
        public bool aIn
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
                output = !(aIn && bIn);
                OnStateChanged?.Invoke(output);
            }
        }
        public bool bIn
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
                output = !(aIn && bIn);
                OnStateChanged?.Invoke(output);
            }
        }
        public bool output { get; private set; }

        public Action<bool> OnStateChanged;



        public Nand()
        {
            aIn = false;
            bIn = false;
            output = true;
        }

        public void ConnectA(Nand other)
        {
            other.OnStateChanged += (value) => aIn = value;
        }

        public void ConnectB(Nand other)
        {
            other.OnStateChanged += (value) => bIn = value;
        }

        public void ConnectA(Pin other)
        {
            other.OnStateChanged += (value) => aIn = value;
        }

        public void ConnectB(Pin other)
        {
            other.OnStateChanged += (value) => bIn = value;
        }



    }
}
