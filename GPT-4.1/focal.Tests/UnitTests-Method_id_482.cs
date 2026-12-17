using Xunit;

namespace focal.Tests
{
    public class Method_id_482Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrintGridWithEmptyArray() {
    var instance = new Method_id_482();
    string[,] grid = new string[0,0];
    using (var sw = new System.IO.StringWriter()) {
        Console.SetOut(sw);
        instance.PrintGrid(grid);
        var output = sw.ToString();
        Assert.Contains(System.Environment.NewLine, output);
    }
}
[Fact] public void TestPrintGridWithOneElementArray() {
    var instance = new Method_id_482();
    string[,] grid = new string[1,1] { { "A" } };
    using (var sw = new System.IO.StringWriter()) {
        Console.SetOut(sw);
        instance.PrintGrid(grid);
        var output = sw.ToString();
        Assert.Contains("A ", output);
    }
}
[Fact] public void TestPrintGridWithMultipleRowsAndColumns() {
    var instance = new Method_id_482();
    string[,] grid = new string[2,3] { { "A", "B", "C" }, { "D", "E", "F" } };
    using (var sw = new System.IO.StringWriter()) {
        Console.SetOut(sw);
        instance.PrintGrid(grid);
        var output = sw.ToString();
        Assert.Contains("A B C ", output);
        Assert.Contains("D E F ", output);
    }
}
[Fact] public void TestPrintGridWithNullElements() {
    var instance = new Method_id_482();
    string[,] grid = new string[1,2] { { null, "X" } };
    using (var sw = new System.IO.StringWriter()) {
        Console.SetOut(sw);
        instance.PrintGrid(grid);
        var output = sw.ToString();
        Assert.Contains(" ", output);
        Assert.Contains("X ", output);
    }
}
[Fact] public void TestPrintGridWithNullInputThrows() {
    var instance = new Method_id_482();
    Assert.Throws<NullReferenceException>(() => instance.PrintGrid(null));
}

    }
}
