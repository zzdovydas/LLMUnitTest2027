using Xunit;

namespace focal.Tests
{
    public class Method_id_138Tests
    {
        // Generated tests will be inserted below.
        [Xunit.Fact] public void TestZeroByZeroMatrixReturnsZeroByZeroMatrix() { var method = typeof(Method_id_138).GetMethod("Transpose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[0, 0]; var result = (int[,])method.Invoke(null, new object[] { input }); Xunit.Assert.Equal(0, result.GetLength(0)); Xunit.Assert.Equal(0, result.GetLength(1)); }
[Xunit.Fact] public void TestZeroRowMatrixReturnsMatrixWithOriginalColumnCountAsRows() { var method = typeof(Method_id_138).GetMethod("Transpose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[0, 3]; var result = (int[,])method.Invoke(null, new object[] { input }); Xunit.Assert.Equal(3, result.GetLength(0)); Xunit.Assert.Equal(0, result.GetLength(1)); }
[Xunit.Fact] public void TestZeroColumnMatrixReturnsMatrixWithOriginalRowCountAsColumns() { var method = typeof(Method_id_138).GetMethod("Transpose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[2, 0]; var result = (int[,])method.Invoke(null, new object[] { input }); Xunit.Assert.Equal(0, result.GetLength(0)); Xunit.Assert.Equal(2, result.GetLength(1)); }
[Xunit.Fact] public void TestSingleElementMatrixPreservesElementAtTransposedPosition() { var method = typeof(Method_id_138).GetMethod("Transpose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[1, 1]; input[0, 0] = -7; var result = (int[,])method.Invoke(null, new object[] { input }); Xunit.Assert.Equal(1, result.GetLength(0)); Xunit.Assert.Equal(1, result.GetLength(1)); Xunit.Assert.Equal(-7, result[0, 0]); }
[Xunit.Fact] public void TestRectangularMatrixTransposesAllElements() { var method = typeof(Method_id_138).GetMethod("Transpose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[2, 3]; input[0, 0] = 1; input[0, 1] = -2; input[0, 2] = 3; input[1, 0] = 40; input[1, 1] = 5; input[1, 2] = 600; var result = (int[,])method.Invoke(null, new object[] { input }); Xunit.Assert.Equal(3, result.GetLength(0)); Xunit.Assert.Equal(2, result.GetLength(1)); Xunit.Assert.Equal(1, result[0, 0]); Xunit.Assert.Equal(-2, result[1, 0]); Xunit.Assert.Equal(3, result[2, 0]); Xunit.Assert.Equal(40, result[0, 1]); Xunit.Assert.Equal(5, result[1, 1]); Xunit.Assert.Equal(600, result[2, 1]); }
[Xunit.Fact] public void TestNullMatrixThrowsNullReferenceException() { var method = typeof(Method_id_138).GetMethod("Transpose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var exception = Xunit.Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { null })); Xunit.Assert.IsType<System.NullReferenceException>(exception.InnerException); }

    }
}
