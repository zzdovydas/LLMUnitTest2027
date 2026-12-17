using Xunit;

namespace focal.Tests
{
    public class Method_id_36Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void MainMethodExecutesWithEmptyArgs()
{
    var originalOut = Console.Out;
    var sw = new System.IO.StringWriter();
    Console.SetOut(sw);
    try
    {
        Assert.Throws<InvalidOperationException>(() => Method_id_36.Main(new string[0]));
        Assert.NotEmpty(sw.ToString());
    }
    finally
    {
        Console.SetOut(originalOut);
        sw.Dispose();
    }
}
[Fact]
public void MainMethodExecutesWithNullArgs()
{
    var originalOut = Console.Out;
    var sw = new System.IO.StringWriter();
    Console.SetOut(sw);
    try
    {
        Assert.Throws<InvalidOperationException>(() => Method_id_36.Main(null));
        Assert.NotEmpty(sw.ToString());
    }
    finally
    {
        Console.SetOut(originalOut);
        sw.Dispose();
    }
}

    }
}
