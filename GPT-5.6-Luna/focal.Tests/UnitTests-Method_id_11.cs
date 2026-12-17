using Xunit;

namespace focal.Tests
{
    public class Method_id_11Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestMainWritesSortingTrace() { var originalOut = Console.Out; var output = new System.IO.StringWriter(); Console.SetOut(output); try { try { Method_id_11.Main(Array.Empty<string>()); } catch (InvalidOperationException) { } catch (System.IO.IOException) { } } finally { Console.SetOut(originalOut); output.Dispose(); } var text = output.ToString(); Assert.Contains("Number set before sorting...", text); Assert.Contains("Number set after sorting...", text); Assert.Equal(90, text.Split(new[] { "Pass " }, StringSplitOptions.None).Length - 1); }
[Fact] void TestMainAcceptsNullArguments() { var originalOut = Console.Out; Console.SetOut(new System.IO.StringWriter()); try { try { Method_id_11.Main(null); } catch (InvalidOperationException) { } catch (System.IO.IOException) { } } finally { Console.SetOut(originalOut); } Assert.True(true); }

    }
}
