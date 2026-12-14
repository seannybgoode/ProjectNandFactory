using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectNandFactory
{
    internal class Chip
    {
        string Name;
        List<Pin> inputPins;
        List<Pin> outputPins;
        List<Nand> nandGates;

        public Chip(string name, List<Pin> inputPins, List<Pin> outputPins, List<Nand> nandGates)
        {
            Name = name;
            this.inputPins = inputPins;
            this.outputPins = outputPins;
            this.nandGates = nandGates;
        }

        public Chip () {
            Name = "Nand";
            inputPins = new List<Pin>();
            outputPins = new List<Pin>();
            nandGates = new List<Nand>();

            Nand Nand = new Nand();


            Pin Ain =new Pin
            {
                Name = "Ain",
                State = false,
            };

            Pin Bin = new Pin
            {
                Name = "Bin",
                State = false,
            };
            inputPins.Add(Ain);
            inputPins.Add(Bin);

            Nand.ConnectA(Ain);
            Nand.ConnectB(Bin);
            nandGates.Add(Nand);

            Pin output = new Pin
            {
                Name = "Output",
                State = true,
            };
            output.ConnectPin(Nand);
            outputPins.Add(output);

        }

    }
}
