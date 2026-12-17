using Xunit;

namespace focal.Tests
{
    public class Method_id_145Tests
    {
        // Generated tests will be inserted below.
        class MethodId145ManualTests
{
    [Fact]
    void TestManualInputPopulatesMatrix()
    {
        lock (typeof(Method_id_145))
        {
            var originalInput = Console.In;
            var originalOutput = Console.Out;
            try
            {
                Console.SetIn(new System.IO.StringReader("0\n-2147483648\n2147483647\n0\n-9\n"));
                var output = new System.IO.StringWriter();
                Console.SetOut(output);
                var matrix = new int[2, 2];

                Method_id_145.InputMatrix(ref matrix);

                Assert.Equal(-2147483648, matrix[0, 0]);
                Assert.Equal(2147483647, matrix[0, 1]);
                Assert.Equal(0, matrix[1, 0]);
                Assert.Equal(-9, matrix[1, 1]);
                Assert.Contains("Enter matrix elements.", output.ToString());
                Assert.Contains("[0][0]:", output.ToString());
                Assert.Contains("[1][1]:", output.ToString());
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }
    }
}
class MethodId145RandomTests
{
    [Fact]
    void TestRandomInputPopulatesEveryMatrixElementWithinRange()
    {
        lock (typeof(Method_id_145))
        {
            var originalInput = Console.In;
            var originalOutput = Console.Out;
            try
            {
                Console.SetIn(new System.IO.StringReader("1\n"));
                var output = new System.IO.StringWriter();
                Console.SetOut(output);
                var matrix = new int[3, 3];

                Method_id_145.InputMatrix(ref matrix);

                for (var i = 0; i < matrix.GetLength(0); i++)
                {
                    for (var j = 0; j < matrix.GetLength(1); j++)
                    {
                        Assert.InRange(matrix[i, j], -9, 9);
                        Assert.Contains("[" + i + "][" + j + "]: " + matrix[i, j], output.ToString());
                    }
                }
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }
    }
}
class MethodId145EmptyManualTests
{
    [Fact]
    void TestManualInputAcceptsMatrixWithNoRows()
    {
        lock (typeof(Method_id_145))
        {
            var originalInput = Console.In;
            var originalOutput = Console.Out;
            try
            {
                Console.SetIn(new System.IO.StringReader("0\n"));
                Console.SetOut(new System.IO.StringWriter());
                var matrix = new int[0, 3];

                Method_id_145.InputMatrix(ref matrix);

                Assert.Equal(0, matrix.GetLength(0));
                Assert.Equal(3, matrix.GetLength(1));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }
    }
}
class MethodId145EmptyRandomTests
{
    [Fact]
    void TestRandomInputAcceptsMatrixWithNoColumns()
    {
        lock (typeof(Method_id_145))
        {
            var originalInput = Console.In;
            var originalOutput = Console.Out;
            try
            {
                Console.SetIn(new System.IO.StringReader("1\n"));
                Console.SetOut(new System.IO.StringWriter());
                var matrix = new int[3, 0];

                Method_id_145.InputMatrix(ref matrix);

                Assert.Equal(3, matrix.GetLength(0));
                Assert.Equal(0, matrix.GetLength(1));
            }
            finally
            {
                Console.SetIn(originalInput);
                Console.SetOut(originalOutput);
            }
        }
    }
}
class MethodId145NullTests
{
    [Fact]
    void TestNullMatrixThrowsNullReferenceException()
    {
        int[,] matrix = null;

        Assert.Throws<NullReferenceException>(() => Method_id_145.InputMatrix(ref matrix));
    }
}

    }
}
