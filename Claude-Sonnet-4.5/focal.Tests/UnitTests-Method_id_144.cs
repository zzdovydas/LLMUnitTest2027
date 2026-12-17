using Xunit;

namespace focal.Tests
{
    public class Method_id_144Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementMatrix() { int[,] matrix = new int[1, 1] { { 5 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("5", result); }
[Fact] internal void TestTwoByTwoMatrix() { int[,] matrix = new int[2, 2] { { 1, 2 }, { 3, 4 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("1", result); Assert.Contains("2", result); Assert.Contains("3", result); Assert.Contains("4", result); }
[Fact] internal void TestThreeByThreeMatrix() { int[,] matrix = new int[3, 3] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("1", result); Assert.Contains("5", result); Assert.Contains("9", result); }
[Fact] internal void TestSingleRowMatrix() { int[,] matrix = new int[1, 5] { { 1, 2, 3, 4, 5 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("1", result); Assert.Contains("2", result); Assert.Contains("3", result); Assert.Contains("4", result); Assert.Contains("5", result); }
[Fact] internal void TestSingleColumnMatrix() { int[,] matrix = new int[5, 1] { { 1 }, { 2 }, { 3 }, { 4 }, { 5 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("1", result); Assert.Contains("2", result); Assert.Contains("3", result); Assert.Contains("4", result); Assert.Contains("5", result); }
[Fact] internal void TestMatrixWithNegativeNumbers() { int[,] matrix = new int[2, 2] { { -1, -2 }, { -3, -4 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("-1", result); Assert.Contains("-2", result); Assert.Contains("-3", result); Assert.Contains("-4", result); }
[Fact] internal void TestMatrixWithZeros() { int[,] matrix = new int[2, 2] { { 0, 0 }, { 0, 0 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("0", result); }
[Fact] internal void TestRectangularMatrix() { int[,] matrix = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); Assert.Contains("1", result); Assert.Contains("6", result); }
[Fact] internal void TestMatrixOutputFormat() { int[,] matrix = new int[2, 2] { { 1, 2 }, { 3, 4 } }; var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_144.OutputMatrix(in matrix); string result = output.ToString(); string[] lines = result.Split(new[] { Environment.NewLine }, StringSplitOptions.None); Assert.True(lines.Length >= 3); }

    }
}
