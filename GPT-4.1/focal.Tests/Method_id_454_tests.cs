using Xunit;

namespace focal.Tests
{
    public class Method_id_454Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void RemoveDuplicatesWithNoDuplicatesReturnsOriginalList() { var instance = new Method_id_454(); var input = new List<string> {"A", "B", "C"}; var expected = new List<string> {"A", "B", "C"}; var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }
[Fact] public void RemoveDuplicatesWithOneSetOfDuplicatesRemovesCorrectly() { var instance = new Method_id_454(); var input = new List<string> {"Hello", "World", "Hello"}; var expected = new List<string> {"World"}; var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }
[Fact] public void RemoveDuplicatesWithMultipleDistinctDuplicatesRemovesAll() { var instance = new Method_id_454(); var input = new List<string> {"foo", "bar", "baz", "foo", "bar"}; var expected = new List<string> {"baz"}; var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }
[Fact] public void RemoveDuplicatesWithAllElementsSameReturnsEmptyList() { var instance = new Method_id_454(); var input = new List<string> {"same", "same", "same"}; var expected = new List<string> { }; var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }
[Fact] public void RemoveDuplicatesWithEmptyInputReturnsEmptyList() { var instance = new Method_id_454(); var input = new List<string>(); var expected = new List<string>(); var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }
[Fact] public void RemoveDuplicatesWithSingleElementReturnsSameList() { var instance = new Method_id_454(); var input = new List<string> {"single"}; var expected = new List<string> {"single"}; var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }
[Fact] public void RemoveDuplicatesWithNullElementsTreatsNullsAsDuplicates() { var instance = new Method_id_454(); var input = new List<string> {null, "a", null, "b", "a"}; var expected = new List<string> {"b"}; var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }
[Fact] public void RemoveDuplicatesWithAdjacentAndNonAdjacentDuplicatesRemovesAllOccurrences() { var instance = new Method_id_454(); var input = new List<string> {"a", "b", "c", "a", "d", "b"}; var expected = new List<string> {"c", "d"}; var result = instance.RemoveDuplicates(input); Assert.Equal(expected, result); }

    }
}
