using Xunit;

namespace focal.Tests
{
    public class Method_id_355Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { var instance = new Method_id_355(); Assert.Throws<NullReferenceException>(() => instance.FindNextGreaterElement(null)); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[0]); Assert.Empty(result); }
[Fact] public void TestSingleElementReturnsMinusOne() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[] { 5 }); Assert.Equal(new int[] { -1 }, result); }
[Fact] public void TestIncreasingArrayReturnsNextElements() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[] { 1, 2, 3, 4 }); Assert.Equal(new int[] { 2, 3, 4, -1 }, result); }
[Fact] public void TestDecreasingArrayReturnsAllMinusOne() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[] { 4, 3, 2, 1 }); Assert.Equal(new int[] { -1, -1, -1, -1 }, result); }
[Fact] public void TestMixedArrayReturnsCorrectNextGreater() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[] { 4, 5, 2, 25 }); Assert.Equal(new int[] { 5, 25, 25, -1 }, result); }
[Fact] public void TestDuplicateElementsAreNotConsideredGreater() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[] { 2, 2, 2 }); Assert.Equal(new int[] { -1, -1, -1 }, result); }
[Fact] public void TestMultiplePopsFromStack() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[] { 5, 4, 3, 2, 10 }); Assert.Equal(new int[] { 10, 10, 10, 10, -1 }, result); }
[Fact] public void TestNegativeNumbers() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[] { -3, -1, -2, 0 }); Assert.Equal(new int[] { -1, 0, 0, -1 }, result); }

    }
}
