using Xunit;

namespace focal.Tests
{
    public class Method_id_454Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyListReturnsEmptyList() { var method = new Method_id_454(); var input = new List<string>(); var result = method.RemoveDuplicates(input); Assert.Empty(result); }
[Fact] public void TestSingleElementReturnsSameList() { var method = new Method_id_454(); var input = new List<string> { "A" }; var result = method.RemoveDuplicates(input); Assert.Equal(new List<string> { "A" }, result); }
[Fact] public void TestNoDuplicatesReturnsSameList() { var method = new Method_id_454(); var input = new List<string> { "Hello", "World" }; var result = method.RemoveDuplicates(input); Assert.Equal(new List<string> { "Hello", "World" }, result); }
[Fact] public void TestDuplicatesRemoved() { var method = new Method_id_454(); var input = new List<string> { "Hello", "World", "Hello" }; var result = method.RemoveDuplicates(input); Assert.Equal(new List<string> { "World" }, result); }
[Fact] public void TestImmediateDuplicatesRemoved() { var method = new Method_id_454(); var input = new List<string> { "A", "A" }; var result = method.RemoveDuplicates(input); Assert.Empty(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { var method = new Method_id_454(); Assert.Throws<NullReferenceException>(() => method.RemoveDuplicates(null)); }
[Fact] public void TestNullElementThrowsArgumentNullException() { var method = new Method_id_454(); var input = new List<string> { "A", null }; Assert.Throws<ArgumentNullException>(() => method.RemoveDuplicates(input)); }
[Fact] public void TestMultipleDuplicatesSkipsSomeDueToIndexShift() { var method = new Method_id_454(); var input = new List<string> { "A", "B", "A", "B" }; var result = method.RemoveDuplicates(input); Assert.Equal(new List<string> { "B", "B" }, result); }

    }
}
