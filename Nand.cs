using System;

namespace ProjectNandFactory
{
    public class Nand : ComponentBase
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
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        public override Action<bool> OnStateChanged { get; set; }



        public Nand()
        {
            Id = Guid.NewGuid();
            Name = "Nand";
            aIn = false;
            bIn = false;
            output = true;
        }

        public void ConnectA(ComponentBase other)
        {
            other.OnStateChanged += (value) => aIn = value;
        }

        public void ConnectB(ComponentBase other)
        {
            other.OnStateChanged += (value) => bIn = value;
        }



    }
}
