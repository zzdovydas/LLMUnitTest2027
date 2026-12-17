using Xunit;

namespace focal.Tests
{
    public class Method_id_486Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStartIndexFirstIsSmallest() { var instance = new Method_id_486(); int[] array = {2, 3, 1}; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] public void TestStartIndexSecondIsSmallest() { var instance = new Method_id_486(); int[] array = {5, 1, 3}; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] public void TestStartIndexThirdIsSmallest() { var instance = new Method_id_486(); int[] array = {8, 7, 2}; int result = instance.SmallestNumber(0, array); Assert.Equal(2, result); }
[Fact] public void TestStartIndexFirstAndSecondAreEqualAndSmallest() { var instance = new Method_id_486(); int[] array = {3, 3, 4}; int result = instance.SmallestNumber(0, array); Assert.Equal(3, result); }
[Fact] public void TestStartIndexAllEqual() { var instance = new Method_id_486(); int[] array = {1, 1, 1}; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] public void TestStartIndexFirstSecondEqualThirdSmaller() { var instance = new Method_id_486(); int[] array = {5, 5, 2}; int result = instance.SmallestNumber(0, array); Assert.Equal(2, result); }
[Fact] public void TestThrowsIndexOutOfRangeWhenArrayTooSmall() { var instance = new Method_id_486(); int[] array = {1,2}; Assert.Throws<IndexOutOfRangeException>(() => instance.SmallestNumber(0, array)); }

    }
}
