using Xunit;

namespace focal.Tests
{
    public class Method_id_25Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMergeBothEmptyReturnsEmptyArray() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); var result = (int[])method.Invoke(instance, new object[] { new int[0], new int[0] }); Assert.Empty(result); }
[Fact] public void TestMergeFirstArrayRemainingElementsAreCopied() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); var result = (int[])method.Invoke(instance, new object[] { new int[] { 3, 4 }, new int[] { 1, 2 } }); Assert.Equal(new int[] { 1, 2, 3, 4 }, result); }
[Fact] public void TestMergeSecondArrayEmptyReturnsFirstArrayCopy() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); var result = (int[])method.Invoke(instance, new object[] { new int[] { 1, 2 }, new int[0] }); Assert.Equal(new int[] { 1, 2 }, result); }
[Fact] public void TestMergeSecondArraySingleRemainingElementIsNotCopied() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); var result = (int[])method.Invoke(instance, new object[] { new int[] { 1 }, new int[] { 2 } }); Assert.Equal(new int[] { 1, 0 }, result); }
[Fact] public void TestMergeFirstEmptySecondSingleElementReturnsZeroFilledArray() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); var result = (int[])method.Invoke(instance, new object[] { new int[0], new int[] { 5 } }); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void TestMergeEqualElementsTakesFromSecondArrayFirst() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); var result = (int[])method.Invoke(instance, new object[] { new int[] { 1 }, new int[] { 1 } }); Assert.Equal(new int[] { 1, 1 }, result); }
[Fact] public void TestMergeNullFirstArrayThrowsNullReferenceException() { var instance = new Method_id_25(); var method = typeof(Method_id_25).GetMethod("Merger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { null, new int[] { 1 } })); Assert.IsType<NullReferenceException>(ex.InnerException); }

    }
}
