using System;

namespace Zakon_Oma_vr3.Models
{
    public static class OhmsLawCalculator
    {
        public static double CalculateCurrent(double voltage, double resistance)
        {
            if (voltage < 0 || resistance < 0) throw new ArgumentException("Значения не могут быть отрицательными");
            if (resistance == 0) throw new ArgumentException("Сопротивление не может быть равно нулю");
            return voltage / resistance;
        }

        public static double CalculateVoltage(double current, double resistance)
        {
            if (current < 0 || resistance < 0) throw new ArgumentException("Значения не могут быть отрицательными");
            return current * resistance;
        }

        public static double CalculateResistance(double voltage, double current)
        {
            if (voltage < 0 || current < 0) throw new ArgumentException("Значения не могут быть отрицательными");
            if (current == 0) throw new ArgumentException("Сила тока не может быть равна нулю");
            return voltage / current;
        }
    }
    public static class InputValidator
    {
        public static bool IsEmptyOrWhitespace(string input) => string.IsNullOrWhiteSpace(input);
        public static bool IsNumeric(string input) => double.TryParse(input, out _);
    }

}