using Xunit;

namespace focal.Tests
{
    public class Method_id_25Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestBothInputsEmptyReturnsEmptyArray() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { new int[0], new int[0] }); Assert.Empty(result); }
[Fact] void TestFirstInputRemainderIsCopied() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var first = new[] { 1, 3 }; var second = new[] { 2 }; var result = (int[])method.Invoke(instance, new object[] { first, second }); Assert.Equal(new[] { 1, 2, 3 }, result); }
[Fact] void TestSecondInputSingleRemainderLeavesDefaultElement() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var first = new[] { 2 }; var second = new[] { 1, 3 }; var result = (int[])method.Invoke(instance, new object[] { first, second }); Assert.Equal(new[] { 1, 2, 0 }, result); }
[Fact] void TestFirstInputEmptyCopiesSingleSecondElement() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { new int[0], new[] { 7 } }); Assert.Equal(new[] { 0 }, result); }
[Fact] void TestSecondInputEmptyCopiesAllFirstElements() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var first = new[] { -2, 0, 4 }; var result = (int[])method.Invoke(instance, new object[] { first, new int[0] }); Assert.Equal(first, result); }
[Fact] void TestEqualValuesUseSecondInputFirst() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { new[] { 2 }, new[] { 2 } }); Assert.Equal(new[] { 2, 2 }, result); }
[Fact] void TestNullFirstInputThrowsNullReferenceException() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { null, new int[0] })); Assert.IsType<NullReferenceException>(exception.InnerException); }
[Fact] void TestNullSecondInputThrowsNullReferenceException() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { new int[0], null })); Assert.IsType<NullReferenceException>(exception.InnerException); }

    }
}
