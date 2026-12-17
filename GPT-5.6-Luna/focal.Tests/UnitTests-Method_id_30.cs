using Xunit;

namespace focal.Tests
{
    public class Method_id_30Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestRunAppWritesStudentsInAlphabeticalOrder()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    var expected = string.Join(System.Environment.NewLine, new[] { "Advaith", "Chandni", "Faisal", "Guru", "Kamleshwar", "Karuna", "Mark", "Nazia", "Sangeeta", "Tania" }) + System.Environment.NewLine;
    var actual = string.Empty;
    System.Console.SetOut(writer);

    try
    {
        Method_id_30.runApp();
        actual = writer.ToString();
    }
    finally
    {
        System.Console.SetOut(originalOutput);
        writer.Dispose();
    }

    Xunit.Assert.Equal(expected, actual);
}

    }
}
