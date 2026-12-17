using Xunit;

namespace focal.Tests
{
    public class Method_id_351Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayRemainsUnchanged() { var sut = new Method_id_351(); var values = new int[0]; sut.Sort(values); Assert.Empty(values); }
[Fact] void TestSingleElementRemainsUnchanged() { var sut = new Method_id_351(); var values = new[] { 42 }; sut.Sort(values); Assert.Equal(new[] { 42 }, values); }
[Fact] void TestDuplicateValuesAreSorted() { var sut = new Method_id_351(); var values = new[] { 15, 0, 15, 255, 16, 0, 1, 255, 4096, 4095 }; sut.Sort(values); Assert.Equal(new[] { 0, 0, 1, 15, 15, 16, 255, 255, 4095, 4096 }, values); }
[Fact] void TestValuesAcrossAllNibblesAreSorted() { var sut = new Method_id_351(); var values = new[] { 2147483647, 268435456, 251658240, 16777216, 15728640, 1048576, 983040, 65536, 61440, 4096, 3840, 256, 240, 16, 15, 1, 0 }; sut.Sort(values); Assert.Equal(new[] { 0, 1, 15, 16, 240, 256, 3840, 4096, 61440, 65536, 983040, 1048576, 15728640, 16777216, 251658240, 268435456, 2147483647 }, values); }
[Fact] void TestAlreadySortedValuesRemainSorted() { var sut = new Method_id_351(); var values = new[] { 0, 1, 15, 16, 240, 256, 4095, 4096, 65535, 65536, 1048575, 1048576, 16777215, 16777216, 2147483647 }; sut.Sort(values); Assert.Equal(new[] { 0, 1, 15, 16, 240, 256, 4095, 4096, 65535, 65536, 1048575, 1048576, 16777215, 16777216, 2147483647 }, values); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var sut = new Method_id_351(); Assert.Throws<System.NullReferenceException>(() => sut.Sort(null)); }
[Fact] void TestNegativeValueThrowsIndexOutOfRangeException() { var sut = new Method_id_351(); var values = new[] { -1 }; Assert.Throws<System.IndexOutOfRangeException>(() => sut.Sort(values)); }

    }
}
