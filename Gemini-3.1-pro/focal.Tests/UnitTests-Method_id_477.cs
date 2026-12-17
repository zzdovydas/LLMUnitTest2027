using Xunit;

namespace focal.Tests
{
    public class Method_id_477Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMixedArrayElementsCorrectlySubtracted() { var instance = new Method_id_477(); int[] array = new int[] { 5, 0, -3, 10 }; int number = 2; instance.SubtractElements(array, number); Assert.Equal(3, array[0]); Assert.Equal(0, array[1]); Assert.Equal(-3, array[2]); Assert.Equal(8, array[3]); }
[Fact] public void TestEmptyArrayNoException() { var instance = new Method_id_477(); int[] array = new int[0]; int number = 5; instance.SubtractElements(array, number); Assert.Empty(array); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_477(); int[] array = null; int number = 5; Assert.Throws<NullReferenceException>(() => instance.SubtractElements(array, number)); }

    }
}
