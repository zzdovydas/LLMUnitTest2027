using Xunit;

namespace focal.Tests
{
    public class Method_id_355Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindNextGreaterElementWithNullArrayThrowsArgumentNullException() { var instance = new Method_id_355(); Assert.Throws<ArgumentNullException>(() => instance.FindNextGreaterElement(null)); }
[Fact] public void FindNextGreaterElementWithEmptyArrayReturnsEmpty() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[0]); Assert.Empty(result); }
[Fact] public void FindNextGreaterElementWithSingleElementReturnsMinusOneArray() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[]{ 10 }); Assert.Equal(new int[]{ -1 }, result); }
[Fact] public void FindNextGreaterElementWithStrictlyIncreasingArrayReturnsNextValues() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[]{ 1, 2, 3 }); Assert.Equal(new int[]{ 2, 3, -1 }, result); }
[Fact] public void FindNextGreaterElementWithStrictlyDecreasingArrayReturnsMinusOnes() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[]{ 3, 2, 1 }); Assert.Equal(new int[]{ -1, -1, -1 }, result); }
[Fact] public void FindNextGreaterElementWithMixedValuesReturnsExpected() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[]{ 2, 1, 2, 4, 3 }); Assert.Equal(new int[]{ 4, 2, 4, -1, -1 }, result); }
[Fact] public void FindNextGreaterElementWithAllSameValuesReturnsMinusOnes() { var instance = new Method_id_355(); var result = instance.FindNextGreaterElement(new int[]{ 5, 5, 5 }); Assert.Equal(new int[]{ -1, -1, -1 }, result); }

    }
}
