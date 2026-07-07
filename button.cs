using System;
using System.Collections.Generic;
using System.Text;

namespace dotassign3
{
    internal class button : Ibutton
    {
        public void Click()
        {
            Console.WriteLine("Button clicked");
    }
    public void DoubleClick()
        {
            Console.WriteLine("Button double clicked");
        }
    }
}
