using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectNandFactory
{
    internal class Chip
    {
        public string Name;
        public Guid Id;
        List<Pin> inputPins;
        List<Pin> outputPins;
        List<Nand> nandGates;

        public Chip(string name, List<Pin> inputPins, List<Pin> outputPins, List<Nand> nandGates)
        {
            Name = name;
            Id = Guid.NewGuid();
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


            Pin Ain =new Pin("Ain");

            Pin Bin = new Pin("Bin");
            inputPins.Add(Ain);
            inputPins.Add(Bin);

            Nand.ConnectA(Ain);
            Nand.ConnectB(Bin);
            nandGates.Add(Nand);

            Pin output = new Pin("Output");
            output.ConnectPin(Nand);
            outputPins.Add(output);

        }



        public void AddNandGate(Nand nand)
        {
            throw new NotImplementedException();
            //add and connect gates by Guid? //how to integrate Nand, via inheritance maybe? or just have a list of Nand and connect them via their input/output pin
        }

    }
}
