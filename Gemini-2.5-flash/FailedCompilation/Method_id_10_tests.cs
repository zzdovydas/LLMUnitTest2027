using Xunit;

namespace focal.Tests
{
    public class Method_id_10Tests
    {
        // Generated tests will be inserted below.
        using System;using System.IO;using Xunit;public class MethodId10Tests{  [Fact] public void MainMethodRunsWithoutExceptions()  {    var originalOut = Console.Out;    var originalIn = Console.In;    var stringWriter = new StringWriter();    var stringReader = new StringReader("anykey\n");    Console.SetOut(stringWriter);    Console.SetIn(stringReader);    Method_id_10.Main(null);    Assert.NotNull(stringWriter.ToString());    Assert.True(stringWriter.ToString().Length > 0);    Console.SetOut(originalOut);    Console.SetIn(originalIn);  }}

    }
}
