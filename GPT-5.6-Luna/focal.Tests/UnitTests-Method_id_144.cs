using Xunit;

namespace focal.Tests
{
    public class Method_id_144Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestRectangularMatrixWritesAllValues()
{
    int[,] matrix =
    {
        { 1, -2, 0 },
        { 7, 8, 9 }
    };
    System.IO.StringWriter writer = new System.IO.StringWriter(System.Globalization.CultureInfo.InvariantCulture);
    System.IO.TextWriter originalOutput = System.Console.Out;
    try
    {
        System.Console.SetOut(writer);
        Method_id_144.OutputMatrix(in matrix);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
    Xunit.Assert.Equal(" 1 -2 0" + System.Environment.NewLine + " 7 8 9" + System.Environment.NewLine + System.Environment.NewLine, writer.ToString());
}
[Fact]
void TestZeroRowMatrixWritesOnlyTrailingLine()
{
    int[,] matrix = new int[0, 3];
    System.IO.StringWriter writer = new System.IO.StringWriter(System.Globalization.CultureInfo.InvariantCulture);
    System.IO.TextWriter originalOutput = System.Console.Out;
    try
    {
        System.Console.SetOut(writer);
        Method_id_144.OutputMatrix(in matrix);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
    Xunit.Assert.Equal(System.Environment.NewLine, writer.ToString());
}
[Fact]
void TestZeroColumnMatrixWritesLineForEachRowAndTrailingLine()
{
    int[,] matrix = new int[2, 0];
    System.IO.StringWriter writer = new System.IO.StringWriter(System.Globalization.CultureInfo.InvariantCulture);
    System.IO.TextWriter originalOutput = System.Console.Out;
    try
    {
        System.Console.SetOut(writer);
        Method_id_144.OutputMatrix(in matrix);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
    Xunit.Assert.Equal(System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine, writer.ToString());
}
[Fact]
void TestSingleCellMatrixWritesValueAndBlankLine()
{
    int[,] matrix =
    {
        { -7 }
    };
    System.IO.StringWriter writer = new System.IO.StringWriter(System.Globalization.CultureInfo.InvariantCulture);
    System.IO.TextWriter originalOutput = System.Console.Out;
    try
    {
        System.Console.SetOut(writer);
        Method_id_144.OutputMatrix(in matrix);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
    Xunit.Assert.Equal(" -7" + System.Environment.NewLine + System.Environment.NewLine, writer.ToString());
}
[Fact]
void TestNullMatrixThrowsNullReferenceException()
{
    int[,] matrix = null;
    Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_144.OutputMatrix(in matrix));
}

    }
}
