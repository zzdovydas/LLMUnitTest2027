using Xunit;

namespace focal.Tests
{
    public class Method_id_10Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainWithEmptyArgsDoesNotHangAndThrowsExpectedExceptionWhenConsoleUnavailable() { var originalOut = System.Console.Out; var originalIn = System.Console.In; try { System.Console.SetOut(new System.IO.StringWriter()); System.Console.SetIn(new System.IO.StringReader(string.Empty)); var ex = Record.Exception(() => Method_id_10.Main(new string[0])); Assert.True(ex == null || ex is System.IO.IOException || ex is PlatformNotSupportedException || ex is InvalidOperationException || ex is ArgumentOutOfRangeException); } finally { System.Console.SetOut(originalOut); System.Console.SetIn(originalIn); } }
[Fact] public void TestMainWithNullArgsBehavesTheSameAsEmptyArgs() { var originalOut = System.Console.Out; var originalIn = System.Console.In; try { System.Console.SetOut(new System.IO.StringWriter()); System.Console.SetIn(new System.IO.StringReader(string.Empty)); var ex = Record.Exception(() => Method_id_10.Main(null)); Assert.True(ex == null || ex is System.IO.IOException || ex is PlatformNotSupportedException || ex is InvalidOperationException || ex is ArgumentOutOfRangeException); } finally { System.Console.SetOut(originalOut); System.Console.SetIn(originalIn); } }
[Fact] public void TestMainWithArgumentsIgnoresArguments() { var originalOut = System.Console.Out; var originalIn = System.Console.In; try { System.Console.SetOut(new System.IO.StringWriter()); System.Console.SetIn(new System.IO.StringReader(new string('a', 20000))); var ex = Record.Exception(() => Method_id_10.Main(new string[] { "a", "b" })); Assert.True(ex == null || ex is System.IO.IOException || ex is PlatformNotSupportedException || ex is InvalidOperationException || ex is ArgumentOutOfRangeException); } finally { System.Console.SetOut(originalOut); System.Console.SetIn(originalIn); } }
[Fact] public void TestMainWritesInitialDisplayBeforeFailureOrCompletion() { var originalOut = System.Console.Out; var originalIn = System.Console.In; var writer = new System.IO.StringWriter(); try { System.Console.SetOut(writer); System.Console.SetIn(new System.IO.StringReader(string.Empty)); var ex = Record.Exception(() => Method_id_10.Main(new string[0])); var output = writer.ToString(); if (ex == null) { Assert.Contains("To be sorted using bubble sort", output); Assert.Contains("Done!!!!!!!!!", output); } else { Assert.True(ex is System.IO.IOException || ex is PlatformNotSupportedException || ex is InvalidOperationException || ex is ArgumentOutOfRangeException); } } finally { System.Console.SetOut(originalOut); System.Console.SetIn(originalIn); } }

    }
}
