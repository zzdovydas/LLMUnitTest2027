using Xunit;

namespace focal.Tests
{
    public class Method_id_29Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void MainMethodSortsAndPrintsCorrectly(){StringWriter stringWriter = new StringWriter();TextWriter originalOutput = Console.Out;Console.SetOut(stringWriter);Method_id_29.Main(new string[] { });string expectedOutput = "Original array :" + Environment.NewLine +"98 43 33 67 44 12 " +"\n" + "Sorted array :" + Environment.NewLine +"12 33 43 44 67 98 " +"\n";Assert.Equal(expectedOutput, stringWriter.ToString());Console.SetOut(originalOutput);stringWriter.Dispose();}

    }
}
