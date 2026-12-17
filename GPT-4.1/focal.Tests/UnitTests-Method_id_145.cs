using Xunit;

namespace focal.Tests
{
    public class Method_id_145Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestManualInputMatrixPopulatesMatrix() {
    var inputValues = new Queue<string>(new[] { "0", "1", "2", "3", "4" });
    var output = new StringBuilder();
    Console.SetIn(new System.IO.StringReader("0\n1\n2\n3\n4\n"));
    var originalOut = Console.Out;
    Console.SetOut(new System.IO.StringWriter(output));
    int[,] matrix = new int[2, 2];
    Method_id_145.InputMatrix(ref matrix);
    Console.SetOut(originalOut);
    Assert.Equal(1, matrix[0, 0]);
    Assert.Equal(2, matrix[0, 1]);
    Assert.Equal(3, matrix[1, 0]);
    Assert.Equal(4, matrix[1, 1]);
}
[Fact]
public void TestRandomInputMatrixPopulatesMatrixWithinRange() {
    var output = new StringBuilder();
    Console.SetIn(new System.IO.StringReader("1\n"));
    var originalOut = Console.Out;
    Console.SetOut(new System.IO.StringWriter(output));
    int[,] matrix = new int[3, 3];
    Method_id_145.InputMatrix(ref matrix);
    Console.SetOut(originalOut);
    for (int i = 0; i < 3; i++)
        for (int j = 0; j < 3; j++)
            Assert.InRange(matrix[i, j], -9, 9);
}
[Fact]
public void TestZeroSizedMatrixDoesNotThrow() {
    var output = new StringBuilder();
    Console.SetIn(new System.IO.StringReader("1\n"));
    var originalOut = Console.Out;
    Console.SetOut(new System.IO.StringWriter(output));
    int[,] matrix = new int[0, 0];
    Method_id_145.InputMatrix(ref matrix);
    Console.SetOut(originalOut);
    Assert.Equal(0, matrix.Length);
}
[Fact]
public void TestInvalidFirstInputThrowsFormatException() {
    Console.SetIn(new System.IO.StringReader("notanumber\n"));
    int[,] matrix = new int[1,1];
    Assert.Throws<FormatException>(() => Method_id_145.InputMatrix(ref matrix));
}

    }
}
