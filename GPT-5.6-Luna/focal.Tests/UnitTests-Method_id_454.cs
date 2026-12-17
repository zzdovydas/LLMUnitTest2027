using Xunit;

namespace focal.Tests
{
    public class Method_id_454Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullListThrowsNullReferenceException() { var sut = new Method_id_454(); Assert.Throws<System.NullReferenceException>(() => sut.RemoveDuplicates(null)); }
[Fact] void TestEmptyListReturnsSameEmptyList() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string>(); var result = sut.RemoveDuplicates(input); Assert.Same(input, result); Assert.Empty(result); }
[Fact] void TestSingleItemReturnsOriginalItem() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string> { "Only" }; var result = sut.RemoveDuplicates(input); Assert.Same(input, result); Assert.Equal(new System.Collections.Generic.List<string> { "Only" }, result); }
[Fact] void TestUniqueItemsRemainUnchanged() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string> { "Alpha", "Beta", "Gamma" }; var result = sut.RemoveDuplicates(input); Assert.Same(input, result); Assert.Equal(new System.Collections.Generic.List<string> { "Alpha", "Beta", "Gamma" }, result); }
[Fact] void TestDuplicateItemsAreRemovedEverywhere() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string> { "Hello", "World", "Hello" }; var result = sut.RemoveDuplicates(input); Assert.Equal(new System.Collections.Generic.List<string> { "World" }, result); }
[Fact] void TestRepeatedDuplicateItemsProduceEmptyList() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string> { "Same", "Same", "Same" }; var result = sut.RemoveDuplicates(input); Assert.Empty(result); }
[Fact] void TestRemovingEarlierDuplicateCanLeaveLaterDuplicates() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string> { "A", "A", "B", "B" }; var result = sut.RemoveDuplicates(input); Assert.Equal(new System.Collections.Generic.List<string> { "B", "B" }, result); }
[Fact] void TestStringComparisonIsCaseSensitive() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string> { "cat", "Cat", "cat" }; var result = sut.RemoveDuplicates(input); Assert.Equal(new System.Collections.Generic.List<string> { "Cat" }, result); }
[Fact] void TestNullItemThrowsArgumentNullException() { var sut = new Method_id_454(); var input = new System.Collections.Generic.List<string> { null }; Assert.Throws<System.ArgumentNullException>(() => sut.RemoveDuplicates(input)); }

    }
}
