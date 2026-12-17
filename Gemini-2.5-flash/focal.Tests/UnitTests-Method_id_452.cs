using Xunit;

namespace focal.Tests
{
    public class Method_id_452Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestBothEmptyStringsReturnEmpty() { string str1 = ""; string str2 = ""; string result = Method_id_452.common(str1, str2); Assert.Equal("", result); }
[Fact] public void TestStr1EmptyStr2NonEmptyReturnEmpty() { string str1 = ""; string str2 = "abc"; string result = Method_id_452.common(str1, str2); Assert.Equal("", result); }
[Fact] public void TestStr1NonEmptyStr2EmptyReturnEmpty() { string str1 = "abc"; string str2 = ""; string result = Method_id_452.common(str1, str2); Assert.Equal("", result); }
[Fact] public void TestNoCommonCharactersReturnsEmpty() { string str1 = "abc"; string str2 = "def"; string result = Method_id_452.common(str1, str2); Assert.Equal("", result); }
[Fact] public void TestSomeCommonCharacters() { string str1 = "hello"; string str2 = "world"; System.Collections.Generic.HashSet<char> expectedCommon = new System.Collections.Generic.HashSet<char>() { 'o', 'l' }; string result = Method_id_452.common(str1, str2); System.Collections.Generic.HashSet<char> actualCommon = new System.Collections.Generic.HashSet<char>(result); Assert.True(actualCommon.SetEquals(expectedCommon)); }
[Fact] public void TestAllCommonCharacters() { string str1 = "abc"; string str2 = "cba"; System.Collections.Generic.HashSet<char> expectedCommon = new System.Collections.Generic.HashSet<char>() { 'a', 'b', 'c' }; string result = Method_id_452.common(str1, str2); System.Collections.Generic.HashSet<char> actualCommon = new System.Collections.Generic.HashSet<char>(result); Assert.True(actualCommon.SetEquals(expectedCommon)); }
[Fact] public void TestWithSpecialCharactersAndNumbers() { string str1 = "abc12!"; string str2 = "2cb3@"; System.Collections.Generic.HashSet<char> expectedCommon = new System.Collections.Generic.HashSet<char>() { 'c', 'b', '2' }; string result = Method_id_452.common(str1, str2); System.Collections.Generic.HashSet<char> actualCommon = new System.Collections.Generic.HashSet<char>(result); Assert.True(actualCommon.SetEquals(expectedCommon)); }

    }
}
