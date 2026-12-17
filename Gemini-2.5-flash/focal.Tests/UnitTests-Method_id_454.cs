using Xunit;

namespace focal.Tests
{
    public class Method_id_454Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void RemoveDuplicatesEmptyList() { Method_id_454 instance = new Method_id_454(); List<string> inputList = new List<string>(); List<string> result = instance.RemoveDuplicates(inputList); Assert.Empty(result); Assert.Same(inputList, result); }
[Fact] public void RemoveDuplicatesNullListThrowsNullReferenceException() { Method_id_454 instance = new Method_id_454(); List<string> inputList = null; Assert.Throws<NullReferenceException>(() => instance.RemoveDuplicates(inputList)); }
[Fact] public void RemoveDuplicatesNoDuplicates() { Method_id_454 instance = new Method_id_454(); List<string> inputList = new List<string> { "A", "B", "C" }; List<string> expectedList = new List<string> { "A", "B", "C" }; List<string> result = instance.RemoveDuplicates(inputList); Assert.Equal(expectedList, result); Assert.Same(inputList, result); }
[Fact] public void RemoveDuplicatesSimpleDuplicatePair() { Method_id_454 instance = new Method_id_454(); List<string> inputList = new List<string> { "Hello", "World", "Hello" }; List<string> expectedList = new List<string> { "World" }; List<string> result = instance.RemoveDuplicates(inputList); Assert.Equal(expectedList, result); Assert.Same(inputList, result); }
[Fact] public void RemoveDuplicatesAllSameString() { Method_id_454 instance = new Method_id_454(); List<string> inputList = new List<string> { "Apple", "Apple", "Apple" }; List<string> expectedList = new List<string> { }; List<string> result = instance.RemoveDuplicates(inputList); Assert.Equal(expectedList, result); Assert.Same(inputList, result); }
[Fact] public void RemoveDuplicatesMultipleDistinctDuplicatesInterspersed() { Method_id_454 instance = new Method_id_454(); List<string> inputList = new List<string> { "X", "Y", "X", "Y", "Z" }; List<string> expectedList = new List<string> { "Y", "Y", "Z" }; List<string> result = instance.RemoveDuplicates(inputList); Assert.Equal(expectedList, result); Assert.Same(inputList, result); }
[Fact] public void RemoveDuplicatesDuplicateAtBeginningAndEnd() { Method_id_454 instance = new Method_id_454(); List<string> inputList = new List<string> { "First", "Middle", "First" }; List<string> expectedList = new List<string> { "Middle" }; List<string> result = instance.RemoveDuplicates(inputList); Assert.Equal(expectedList, result); Assert.Same(inputList, result); }
[Fact] public void RemoveDuplicatesDuplicateAtEnd() { Method_id_454 instance = new Method_id_454(); List<string> inputList = new List<string> { "A", "B", "C", "B" }; List<string> expectedList = new List<string> { "A", "C" }; List<string> result = instance.RemoveDuplicates(inputList); Assert.Equal(expectedList, result); Assert.Same(inputList, result); }

    }
}
