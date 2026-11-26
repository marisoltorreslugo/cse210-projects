using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Fractions Project.");
        Fraction fraction = new Fraction();
        Fraction top = new Fraction(5);
        Fraction topBottom = new Fraction(3, 4);

        int topValue1 = fraction.GetTop();
        Console.WriteLine($"top 1 = {topValue1}");

        int topValue2 = top.GetTop();
        Console.WriteLine($"top 2= {topValue2}");

        int topValue3 = topBottom.GetTop();
        Console.WriteLine($"top 3= {topValue3}");

        fraction.SetTop(1);
        fraction.SetBottom(3);
        int topSetter = fraction.GetTop();
        int bottomSetter = fraction.GetBottom();
        Console.WriteLine($"SetTop = {topSetter}");
        Console.WriteLine($"SetBottom = {bottomSetter}");

        string fractionString = fraction.GetFractionString();
        Console.WriteLine($"fraction string = {fractionString}");

        string fractionString2 = top.GetFractionString();
        Console.WriteLine($"fraction string Top = {fractionString2}");

        string fractionString3 = topBottom.GetFractionString();
        Console.WriteLine($"fraction string Top/Bottom= {fractionString3}");

        double fractionDecimal = fraction.GetDecimalValue();
        Console.WriteLine($"fraction decimal = {fractionDecimal:F2}");

        double fractionDecimal2 = top.GetDecimalValue();
        Console.WriteLine($"fraction decimal Top = {fractionDecimal2:F2}");

        double fractionDecimal3 = topBottom.GetDecimalValue();
        Console.WriteLine($"fraction decimal Top/Bottom= {fractionDecimal3:F2}");



    }
}