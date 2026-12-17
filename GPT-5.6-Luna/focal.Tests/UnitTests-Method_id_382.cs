using Xunit;

namespace focal.Tests
{
    public class Method_id_382Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputThrowsArgumentNullException() { var sut = new Method_id_382(); Assert.Throws<ArgumentNullException>(() => sut.FindMax(null)); }
[Fact] void TestEmptyArrayReturnsIntMinimumValue() { var sut = new Method_id_382(); var input = new int[0]; var result = sut.FindMax(input); Assert.Equal(int.MinValue, result); }
[Fact] void TestSingleElementReturnsThatElement() { var sut = new Method_id_382(); var input = new[] { 42 }; var result = sut.FindMax(input); Assert.Equal(42, result); }
[Fact] void TestAllNegativeValuesReturnsLargestValue() { var sut = new Method_id_382(); var input = new[] { -100, -7, -42, -7 }; var result = sut.FindMax(input); Assert.Equal(-7, result); }
[Fact] void TestMixedValuesReturnsLargestValue() { var sut = new Method_id_382(); var input = new[] { -10, 0, 25, 3, -1 }; var result = sut.FindMax(input); Assert.Equal(25, result); }
[Fact] void TestIntegerBoundaryValuesReturnsMaximumValue() { var sut = new Method_id_382(); var input = new[] { int.MinValue, 0, int.MaxValue }; var result = sut.FindMax(input); Assert.Equal(int.MaxValue, result); }
[Fact] void TestOnlyMinimumIntegerReturnsMinimumInteger() { var sut = new Method_id_382(); var input = new[] { int.MinValue }; var result = sut.FindMax(input); Assert.Equal(int.MinValue, result); }

    }
}
