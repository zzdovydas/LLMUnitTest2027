using Xunit;

namespace focal.Tests
{
    public class Method_id_486Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestFirstPairSmallerAndThirdSmallest() { var sut = new Method_id_486(); var array = new[] { 1, 3, 0 }; var result = sut.SmallestNumber(0, array); Assert.Equal(0, result); }
[Fact] void TestFirstPairSmallerAndThirdNotSmaller() { var sut = new Method_id_486(); var array = new[] { 1, 3, 5 }; var result = sut.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] void TestSecondPairSmallerAndThirdSmallest() { var sut = new Method_id_486(); var array = new[] { 3, 1, 0 }; var result = sut.SmallestNumber(0, array); Assert.Equal(0, result); }
[Fact] void TestSecondPairSmallerAndThirdNotSmaller() { var sut = new Method_id_486(); var array = new[] { 3, 1, 5 }; var result = sut.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] void TestEqualFirstPairUsesSecondValue() { var sut = new Method_id_486(); var array = new[] { 2, 2, 1 }; var result = sut.SmallestNumber(0, array); Assert.Equal(1, result); }
[Fact] void TestEqualSmallestAndThirdReturnsEqualValue() { var sut = new Method_id_486(); var array = new[] { 5, 2, 2 }; var result = sut.SmallestNumber(0, array); Assert.Equal(2, result); }
[Fact] void TestNonZeroStartIndexWithNegativeValues() { var sut = new Method_id_486(); var array = new[] { 100, -8, -3, -10, 50 }; var result = sut.SmallestNumber(1, array); Assert.Equal(-10, result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_486(); Assert.Throws<NullReferenceException>(() => sut.SmallestNumber(0, null)); }
[Fact] void TestArrayTooShortThrowsIndexOutOfRangeException() { var sut = new Method_id_486(); var array = new[] { 1, 2 }; Assert.Throws<IndexOutOfRangeException>(() => sut.SmallestNumber(0, array)); }
[Fact] void TestInvalidStartIndexThrowsIndexOutOfRangeException() { var sut = new Method_id_486(); var array = new[] { 1, 2, 3 }; Assert.Throws<IndexOutOfRangeException>(() => sut.SmallestNumber(-1, array)); }

    }
}
