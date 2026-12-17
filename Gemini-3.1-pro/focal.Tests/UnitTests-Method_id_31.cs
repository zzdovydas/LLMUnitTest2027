using Xunit;

namespace focal.Tests
{
    public class Method_id_31Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainAscendingSort() { var input = "3" + Environment.NewLine + "3" + Environment.NewLine + "1" + Environment.NewLine + "2" + Environment.NewLine + "+" + Environment.NewLine; var reader = new System.IO.StringReader(input); System.Console.SetIn(reader); var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); Assert.Throws<System.ArgumentNullException>(() => Method_id_31.Main(new string[0])); var output = writer.ToString(); Assert.Contains("1 2 3", output); }
[Fact] public void TestMainDescendingSort() { var input = "3" + Environment.NewLine + "1" + Environment.NewLine + "3" + Environment.NewLine + "2" + Environment.NewLine + "-" + Environment.NewLine; var reader = new System.IO.StringReader(input); System.Console.SetIn(reader); var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); Assert.Throws<System.ArgumentNullException>(() => Method_id_31.Main(new string[0])); var output = writer.ToString(); Assert.Contains("3 2 1", output); }
[Fact] public void TestMainEmptyArray() { var input = "0" + Environment.NewLine + "+" + Environment.NewLine; var reader = new System.IO.StringReader(input); System.Console.SetIn(reader); var writer = new System.IO.StringWriter(); System.Console.SetOut(writer); Assert.Throws<System.ArgumentNullException>(() => Method_id_31.Main(new string[0])); var output = writer.ToString(); Assert.Contains("Data after sorting in ascending order:", output); }

    }
}
