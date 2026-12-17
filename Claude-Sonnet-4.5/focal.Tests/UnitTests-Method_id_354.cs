using Xunit;

namespace focal.Tests
{
    public class Method_id_354Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortEmptyRange() { var array = new string[] { "hello", "world" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 1, 0, 0, temp); Assert.Equal("hello", array[0]); Assert.Equal("world", array[1]); }
[Fact] public void TestSortSingleElement() { var array = new string[] { "test" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, 0, 0, temp); Assert.Equal("test", array[0]); }
[Fact] public void TestSortTwoElementsAlreadySorted() { var array = new string[] { "abc", "def" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, 1, 0, temp); Assert.Equal("abc", array[0]); Assert.Equal("def", array[1]); }
[Fact] public void TestSortTwoElementsReversed() { var array = new string[] { "def", "abc" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, 1, 0, temp); Assert.Equal("abc", array[0]); Assert.Equal("def", array[1]); }
[Fact] public void TestSortMultipleStrings() { var array = new string[] { "she", "sells", "seashells", "by", "the", "seashore" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("by", array[0]); Assert.Equal("seashells", array[1]); Assert.Equal("seashore", array[2]); Assert.Equal("sells", array[3]); Assert.Equal("she", array[4]); Assert.Equal("the", array[5]); }
[Fact] public void TestSortStringsWithDifferentLengths() { var array = new string[] { "a", "abc", "ab" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("a", array[0]); Assert.Equal("ab", array[1]); Assert.Equal("abc", array[2]); }
[Fact] public void TestSortWithEmptyString() { var array = new string[] { "test", "", "abc" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("", array[0]); Assert.Equal("abc", array[1]); Assert.Equal("test", array[2]); }
[Fact] public void TestSortAllEmptyStrings() { var array = new string[] { "", "", "" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("", array[0]); Assert.Equal("", array[1]); Assert.Equal("", array[2]); }
[Fact] public void TestSortIdenticalStrings() { var array = new string[] { "same", "same", "same" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("same", array[0]); Assert.Equal("same", array[1]); Assert.Equal("same", array[2]); }
[Fact] public void TestSortWithCommonPrefixes() { var array = new string[] { "abc", "abcd", "ab" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("ab", array[0]); Assert.Equal("abc", array[1]); Assert.Equal("abcd", array[2]); }
[Fact] public void TestSortPartialRange() { var array = new string[] { "z", "c", "b", "a", "x" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 1, 3, 0, temp); Assert.Equal("z", array[0]); Assert.Equal("a", array[1]); Assert.Equal("b", array[2]); Assert.Equal("c", array[3]); Assert.Equal("x", array[4]); }
[Fact] public void TestSortWithSpecialCharacters() { var array = new string[] { "@bc", "#bc", "!bc" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("!bc", array[0]); Assert.Equal("#bc", array[1]); Assert.Equal("@bc", array[2]); }
[Fact] public void TestSortWithNumbers() { var array = new string[] { "3", "1", "2" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal("1", array[0]); Assert.Equal("2", array[1]); Assert.Equal("3", array[2]); }
[Fact] public void TestSortStartingAtDepth() { var array = new string[] { "abc", "adc", "aec" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 1, temp); Assert.Equal("abc", array[0]); Assert.Equal("adc", array[1]); Assert.Equal("aec", array[2]); }
[Fact] public void TestSortDepthBeyondStringLength() { var array = new string[] { "a", "b" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 5, temp); Assert.Equal("a", array[0]); Assert.Equal("b", array[1]); }

    }
}
