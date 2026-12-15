using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectNandFactory
{
    public abstract class ComponentBase
    {
        public abstract Action<bool> OnStateChanged { get; set; }
    }
}
