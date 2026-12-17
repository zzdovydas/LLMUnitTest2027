using Xunit;

namespace focal.Tests
{
    public class Method_id_353Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayRemainsUnchanged()
{
    var sorter = new Method_id_353();
    var values = new int[0];

    sorter.Sort(values);

    Assert.Empty(values);
}
[Fact] void TestNullArrayThrowsNullReferenceException()
{
    var sorter = new Method_id_353();

    Assert.Throws<System.NullReferenceException>(() => sorter.Sort(null));
}
[Fact] void TestSingleElementRemainsUnchanged()
{
    var sorter = new Method_id_353();
    var values = new int[] { 42 };

    sorter.Sort(values);

    Assert.Equal(new int[] { 42 }, values);
}
[Fact] void TestSortsValuesAcrossAllNibbles()
{
    var sorter = new Method_id_353();
    var values = new int[] { 0, 268435456, 15, 2147483647, 16, 1, 65535, 256, 4096, 16777215, 1048576, 255, 31, 65536, 4095, 268435455, 1073741824 };
    var expected = new int[] { 0, 1, 15, 16, 31, 255, 256, 4095, 4096, 65535, 65536, 1048576, 16777215, 268435455, 268435456, 1073741824, 2147483647 };

    sorter.Sort(values);

    Assert.Equal(expected, values);
}
[Fact] void TestSortsDuplicateValues()
{
    var sorter = new Method_id_353();
    var values = new int[] { 305419896, 0, 305419896, 1431655765, 15, 15, 1, 16, 255, 256, 1431655765 };
    var expected = new int[] { 0, 1, 15, 15, 16, 255, 256, 305419896, 305419896, 1431655765, 1431655765 };

    sorter.Sort(values);

    Assert.Equal(expected, values);
}
[Theory]
[InlineData(-1)]
[InlineData(-2147483648)]
void TestNegativeValuesThrowIndexOutOfRangeException(int value)
{
    var sorter = new Method_id_353();
    var values = new int[] { value };

    Assert.Throws<System.IndexOutOfRangeException>(() => sorter.Sort(values));
}

    }
}
