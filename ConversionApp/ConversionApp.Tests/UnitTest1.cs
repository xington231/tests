namespace ConversionApp.Tests;

public class ConverterTests
{
    [Test]
    public void StringToInt()
    {
        int result = Converter.StringToInt("123");
        Assert.That(result, Is.EqualTo(123));
    }
    [Test]
    public void IntToString()
    {
        string result = Converter.IntToString(123);
        Assert.That(result, Is.EqualTo("123"));
    }
    [Test]
    public void DoubleToString()
    {
        string result = Converter.DoubleToString(12.3);
        Assert.That(result == "12.3" || result == "12,3", Is.True);
    }
    [Test]
    public void BoolToString()
    {
        string result = Converter.BoolToString(true);
        Assert.That(result, Is.EqualTo("True"));
    }
    [Test]
    public void StringToDateTime()
    {
        DateTime result = Converter.StringToDateTime("12.11.2025", "dd.MM.yyyy");
        DateTime expected = new DateTime(2025, 11, 12);
        Assert.That(result, Is.EqualTo(expected));
    }
}
