using System;
using System.Collections.Generic;
using System.Text;
namespace CalculatorApp
{
    public interface IResultWriter
    {
        void Write(string content);
    }
}