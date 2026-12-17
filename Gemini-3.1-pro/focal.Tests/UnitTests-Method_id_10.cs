using Xunit;

namespace focal.Tests
{
    public class Method_id_10Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MainMethodWithEmptyArgsHandlesConsoleOperationsOrThrowsException() { string[] args = new string[0]; Exception ex = Record.Exception(() => Method_id_10.Main(args)); if (ex != null) { Assert.True(ex is System.InvalidOperationException || ex is System.IO.IOException || ex is System.PlatformNotSupportedException); } }
[Fact] public void MainMethodWithNullArgsHandlesConsoleOperationsOrThrowsException() { string[] args = null; Exception ex = Record.Exception(() => Method_id_10.Main(args)); if (ex != null) { Assert.True(ex is System.InvalidOperationException || ex is System.IO.IOException || ex is System.PlatformNotSupportedException); } }

    }
}
