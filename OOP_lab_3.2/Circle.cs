using System;

namespace Lab3._2
{
    public class Circle
    {
        public string FillColor { get; set; }     
        public string BorderColor { get; set; }   
        public double Radius { get; set; }       

        public Circle(string fillColor, string borderColor, double radius)
        {
            FillColor = fillColor;
            BorderColor = borderColor;
            Radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }

        public double CalculateCircumference()
        {
            return 2 * Math.PI * Radius;
        }

        public override string ToString()
        {
            return $"Коло: радіус = {Radius}, заповнення = {FillColor}, контур = {BorderColor}, " +
                   $"площа = {CalculateArea():F2}, довжина кола = {CalculateCircumference():F2}";
        }
    }
}
