using Xunit;

namespace focal.Tests
{
    public class Method_id_492Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[0], 1); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayReturnsZero() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[] { 5 }, 2); Assert.Equal(0, result); }
[Fact] public void TestNoPairsMatchingDifferenceReturnsZero() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[] { 1, 4, 7 }, 2); Assert.Equal(0, result); }
[Fact] public void TestPairsMatchingDifferenceReturnsCorrectCount() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[] { 1, 3, 4, 5, 7 }, 2); Assert.Equal(3, result); }
[Fact] public void TestNegativeDifference() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[] { 1, 3, 5 }, -2); Assert.Equal(0, result); }
[Fact] public void TestMultipleIdenticalElementsPairs() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[] { 2, 2, 2, 4 }, 2); Assert.Equal(3, result); }
[Fact] public void TestZeroDifferencePairs() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[] { 5, 5, 5 }, 0); Assert.Equal(3, result); }
[Fact] public void TestArrayWithNegativeNumbers() { var instance = new Method_id_492(); var result = instance.GetNumberOfPairs(new int[] { -3, -1, 0, 2 }, 2); Assert.Equal(2, result); }

    }
}
