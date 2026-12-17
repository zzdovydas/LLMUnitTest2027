using Xunit;

namespace focal.Tests
{
    public class Method_id_29Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestMainWritesOriginalAndSortedArrays() { var output = new System.IO.StringWriter(); var originalOutput = System.Console.Out; System.Console.SetOut(output); try { Method_id_29.Main(System.Array.Empty<string>()); } finally { System.Console.SetOut(originalOutput); } var expected = "Original array :" + System.Environment.NewLine + "98 43 33 67 44 12 " + System.Environment.NewLine + "Sorted array :" + System.Environment.NewLine + "12 33 43 44 67 98 " + System.Environment.NewLine; Assert.Equal(expected, output.ToString()); }
[Fact] void TestMainAcceptsNullArguments() { var output = new System.IO.StringWriter(); var originalOutput = System.Console.Out; System.Console.SetOut(output); try { Method_id_29.Main(null); } finally { System.Console.SetOut(originalOutput); } var expected = "Original array :" + System.Environment.NewLine + "98 43 33 67 44 12 " + System.Environment.NewLine + "Sorted array :" + System.Environment.NewLine + "12 33 43 44 67 98 " + System.Environment.NewLine; Assert.Equal(expected, output.ToString()); }

    }
}
