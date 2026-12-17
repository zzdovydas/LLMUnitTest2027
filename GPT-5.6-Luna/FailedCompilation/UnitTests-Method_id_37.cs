using Xunit;

namespace focal.Tests
{
    public class Method_id_37Tests
    {
        // Generated tests will be inserted below.
        class MethodId37Tests
{
    [Fact]
    void MainSortsValuesAndWritesThemInAscendingOrder()
    {
        var originalOut = System.Console.Out;
        var writer = new System.IO.StringWriter();
        string actual;
        try
        {
            System.Console.SetOut(writer);
            Method_id_37.Main(null);
            actual = writer.ToString();
        }
        finally
        {
            System.Console.SetOut(originalOut);
            writer.Dispose();
        }

        var expected = string.Join(System.Environment.NewLine, new string[] { "2 ", "2 ", "4 ", "4 ", "5 ", "8 ", "9 ", "15 ", "16 ", "20 ", "23 " }) + System.Environment.NewLine;
        Xunit.Assert.Equal(expected, actual);
    }
}

    }
}
