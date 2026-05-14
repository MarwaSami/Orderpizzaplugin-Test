
using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace WelcomeApp
{
    
    public class MathPlugin
    {
        [KernelFunction("sqrt")]
        [Description("Calculates the square root of a number")]
        public double Sqrt(double number)
        {
            return Math.Sqrt(number);
        }

        [KernelFunction("power")]
        [Description("Raises a number to a power")]
        public double Power(double number, double exponent)
        {
            return Math.Pow(number, exponent);
        }

        [KernelFunction("multiply")]
        [Description("Multiplies two numbers")]
        public double Multiply(double a, double b)
        {
            return a * b;
        }
    }
}
