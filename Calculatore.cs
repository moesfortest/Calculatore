

namespace Calculatore
{
    public class CalculatorUtility
    {
        public CalculatorUtility()
        {

        }
        public double Pi = 3.14d;
        public decimal Size { get; set; }
        public ColorEnum Color { get; set; }
        public bool IsForStuent { get; set; }
        public bool IsBattery { get; set; }

        public double? Multiply(double numOne, double numeTwo)
        {
            double result = 0;

            try
            {

                result = numOne * numeTwo;
                return result;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }



        }
        public double? Add(double numOne, double numeTwo)
        {
            double result = 0;

            try
            {

                result = numOne +numeTwo;
                return result;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }



        }
    }

    public enum ColorEnum
    {
        Red, Black, Green

    }
}
