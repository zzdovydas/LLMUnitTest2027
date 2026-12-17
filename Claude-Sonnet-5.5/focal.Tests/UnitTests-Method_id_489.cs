using Xunit;

namespace focal.Tests
{
    public class Method_id_489Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyListReturnsZero() { var obj = new Method_id_489(); var input = new List<List<int>>(); var result = obj.NumberOfSpecialNumber(input); Assert.Equal(0, result); }
[Fact] public void TestAllPagesSpecialReturnsCount() { var obj = new Method_id_489(); var input = new List<List<int>> { new List<int> { 1 }, new List<int> { 2, 5 }, new List<int> { 3 } }; var result = obj.NumberOfSpecialNumber(input); Assert.Equal(3, result); }
[Fact] public void TestNoPagesSpecialReturnsZero() { var obj = new Method_id_489(); var input = new List<List<int>> { new List<int> { 2 }, new List<int> { 1, 3 }, new List<int>() }; var result = obj.NumberOfSpecialNumber(input); Assert.Equal(0, result); }
[Fact] public void TestSomePagesSpecialReturnsPartialCount() { var obj = new Method_id_489(); var input = new List<List<int>> { new List<int> { 1, 2 }, new List<int> { 3 }, new List<int> { 3, 4 }, new List<int> { 1, 2, 3 } }; var result = obj.NumberOfSpecialNumber(input); Assert.Equal(2, result); }
[Fact] public void TestNullListThrowsNullReferenceException() { var obj = new Method_id_489(); Assert.Throws<NullReferenceException>(() => obj.NumberOfSpecialNumber(null)); }
[Fact] public void TestNullInnerListThrowsArgumentNullException() { var obj = new Method_id_489(); var input = new List<List<int>> { null }; Assert.Throws<NullReferenceException>(() => obj.NumberOfSpecialNumber(input)); }

    }
}
