using Xunit;

namespace focal.Tests
{
    public class Method_id_492Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsArgumentNullException() { var sut = new Method_id_492(); Assert.Throws<System.ArgumentNullException>(() => sut.GetNumberOfPairs(null, 1)); }
[Fact] public void TestEmptyArrayReturnsZero() { var sut = new Method_id_492(); var input = new int[0]; var actual = sut.GetNumberOfPairs(input, 1); Assert.Equal(0, actual); }
[Fact] public void TestSingleElementArrayReturnsZero() { var sut = new Method_id_492(); var input = new[] { 42 }; var actual = sut.GetNumberOfPairs(input, 0); Assert.Equal(0, actual); }
[Fact] public void TestUnsortedArrayCountsPairsWithExactDifference() { var sut = new Method_id_492(); var input = new[] { 5, 1, 3 }; var actual = sut.GetNumberOfPairs(input, 4); Assert.Equal(1, actual); Assert.Equal(new[] { 1, 3, 5 }, input); }
[Fact] public void TestGreaterDifferenceStopsScanningCurrentIndex() { var sut = new Method_id_492(); var input = new[] { 10, 1, 5 }; var actual = sut.GetNumberOfPairs(input, 4); Assert.Equal(1, actual); }
[Fact] public void TestZeroDifferenceCountsDuplicatePairs() { var sut = new Method_id_492(); var input = new[] { 3, 1, 3, 3 }; var actual = sut.GetNumberOfPairs(input, 0); Assert.Equal(3, actual); }
[Fact] public void TestNegativeDifferenceReturnsZero() { var sut = new Method_id_492(); var input = new[] { 3, 1, 2 }; var actual = sut.GetNumberOfPairs(input, -1); Assert.Equal(0, actual); }
[Fact] public void TestDifferenceLargerThanAllPairDifferencesReturnsZero() { var sut = new Method_id_492(); var input = new[] { 1, 3, 5 }; var actual = sut.GetNumberOfPairs(input, 10); Assert.Equal(0, actual); }

    }
}
