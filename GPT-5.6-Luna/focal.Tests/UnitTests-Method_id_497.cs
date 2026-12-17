using Xunit;

namespace focal.Tests
{
    public class Method_id_497Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsSameInstance() { var sut = new Method_id_497(); var input = new int[0]; var result = sut.QuickSort(input); Assert.Same(input, result); Assert.Empty(result); }
[Fact] void TestSingleElementReturnsSameInstance() { var sut = new Method_id_497(); var input = new[] { 42 }; var result = sut.QuickSort(input); Assert.Same(input, result); Assert.Equal(new[] { 42 }, result); }
[Fact] void TestMixedValuesAreSorted() { var sut = new Method_id_497(); var input = new[] { 3, 1, 4, 1, 5, 2 }; var result = sut.QuickSort(input); Assert.Equal(new[] { 1, 1, 2, 3, 4, 5 }, result); }
[Fact] void TestAlreadySortedValuesRemainSorted() { var sut = new Method_id_497(); var input = new[] { 1, 2, 3, 4, 5 }; var result = sut.QuickSort(input); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result); }
[Fact] void TestReverseSortedValuesAreSorted() { var sut = new Method_id_497(); var input = new[] { 5, 4, 3, 2, 1 }; var result = sut.QuickSort(input); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result); }
[Fact] void TestDuplicateValuesArePreserved() { var sut = new Method_id_497(); var input = new[] { 7, 7, 7, 3, 3, 9, 7 }; var result = sut.QuickSort(input); Assert.Equal(new[] { 3, 3, 7, 7, 7, 7, 9 }, result); }
[Fact] void TestExtremeIntegerValuesAreSorted() { var sut = new Method_id_497(); var input = new[] { 0, int.MaxValue, int.MinValue, 0 }; var result = sut.QuickSort(input); Assert.Equal(new[] { int.MinValue, 0, 0, int.MaxValue }, result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_497(); int[] input = null; Assert.Throws<System.NullReferenceException>(() => sut.QuickSort(input)); }

    }
}
