using Xunit;

namespace focal.Tests
{
    public class Method_id_486Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFirstElementSmallest() { var instance = new Method_id_486(); int[] array = new int[] { 1, 3, 2 }; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] public void TestSecondElementSmallest() { var instance = new Method_id_486(); int[] array = new int[] { 3, 1, 2 }; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] public void TestThirdElementSmallestFromFirst() { var instance = new Method_id_486(); int[] array = new int[] { 2, 3, 1 }; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] public void TestThirdElementSmallestFromSecond() { var instance = new Method_id_486(); int[] array = new int[] { 3, 2, 1 }; int result = instance.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] public void TestStartIndexNotZero() { var instance = new Method_id_486(); int[] array = new int[] { 9, 9, 3, 1, 2 }; int result = instance.SmallestNumber(2, array); Assert.Equal(1, result); }

    }
}
