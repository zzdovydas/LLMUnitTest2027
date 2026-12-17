using Xunit;

namespace focal.Tests
{
    public class Method_id_263Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCreateLevenshteinMatrixBothEmptyStrings() { var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (int[,])method.Invoke(null, new object[] { "", "" }); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestCreateLevenshteinMatrixFirstEmptySecondNonEmpty() { var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (int[,])method.Invoke(null, new object[] { "", "abc" }); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(3, result[0, 3]); }
[Fact] public void TestCreateLevenshteinMatrixFirstNonEmptySecondEmpty() { var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (int[,])method.Invoke(null, new object[] { "ab", "" }); Assert.Equal(3, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(2, result[2, 0]); }
[Fact] public void TestCreateLevenshteinMatrixBothNonEmptyStrings() { var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var result = (int[,])method.Invoke(null, new object[] { "a", "bc" }); Assert.Equal(2, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.Equal(0, result[0, 0]); Assert.Equal(1, result[1, 0]); Assert.Equal(1, result[0, 1]); Assert.Equal(2, result[0, 2]); Assert.Equal(0, result[1, 1]); }
[Fact] public void TestCreateLevenshteinMatrixNullFirstArgumentThrowsException() { var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { null, "abc" })); Assert.IsType<System.NullReferenceException>(exception.InnerException); }
[Fact] public void TestCreateLevenshteinMatrixNullSecondArgumentThrowsException() { var method = typeof(Method_id_263).GetMethod("CreateLevenshteinMatrix", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { "abc", null })); Assert.IsType<System.NullReferenceException>(exception.InnerException); }

    }
}
