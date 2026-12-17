using Xunit;

namespace focal.Tests
{
    public class Method_id_487Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsTrue() { var sut = new Method_id_487(); var array = new int[0]; var result = sut.CheckAligned(array); Assert.True(result); }
[Fact] void TestSingleElementArrayReturnsTrue() { var sut = new Method_id_487(); var array = new[] { int.MinValue }; var result = sut.CheckAligned(array); Assert.True(result); }
[Fact] void TestSortedArrayWithDuplicatesReturnsTrue() { var sut = new Method_id_487(); var array = new[] { int.MinValue, -5, -5, 0, int.MaxValue }; var result = sut.CheckAligned(array); Assert.True(result); }
[Fact] void TestDescendingFirstPairReturnsFalse() { var sut = new Method_id_487(); var array = new[] { 3, 2, 2, 4 }; var result = sut.CheckAligned(array); Assert.False(result); }
[Fact] void TestDescendingLaterPairReturnsFalse() { var sut = new Method_id_487(); var array = new[] { 1, 2, 4, 3, 5 }; var result = sut.CheckAligned(array); Assert.False(result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_487(); int[] array = null; var exception = Assert.Throws<System.NullReferenceException>(() => sut.CheckAligned(array)); Assert.NotNull(exception); }

    }
}
