using System.Globalization;
namespace ConversionApp
{
    public class Converter
    {
        public static int StringToInt(string str)
        {
            return int.Parse(str);
        }
        public static string IntToString(int n)
        {
            return n.ToString();
        }
        public static string DoubleToString(double d)
        {
            return d.ToString();
        }

        public static string BoolToString(bool b)
        {
            return b.ToString();
        }
        public static DateTime StringToDateTime(string str, string format)
        {
            return DateTime.ParseExact(str, format, CultureInfo.InvariantCulture);
        }

        public static void Main(string[] args)
        {
        }
    }
}
