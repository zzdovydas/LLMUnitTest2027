using Xunit;

namespace focal.Tests
{
    public class Method_id_449Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIdenticalStringsReturnsTrue() { var result = Method_id_449.CheckIfAnagram("listen", "listen"); Assert.True(result); }
[Fact] public void TestAnagramStringsReturnsTrue() { var result = Method_id_449.CheckIfAnagram("listen", "silent"); Assert.True(result); }
[Fact] public void TestAnagramStringsWithCaseDifferenceReturnsTrue() { var result = Method_id_449.CheckIfAnagram("Listen", "Silent"); Assert.True(result); }
[Fact] public void TestNonAnagramStringsReturnsFalse() { var result = Method_id_449.CheckIfAnagram("cat", "dog"); Assert.False(result); }
[Fact] public void TestStringsWithDifferentLengthsReturnsFalse() { var result = Method_id_449.CheckIfAnagram("abc", "abcd"); Assert.False(result); }
[Fact] public void TestEmptyStringsReturnsTrue() { var result = Method_id_449.CheckIfAnagram("", ""); Assert.True(result); }
[Fact] public void TestWhitespaceStringsReturnsTrue() { var result = Method_id_449.CheckIfAnagram(" ", " "); Assert.True(result); }
[Fact] public void TestWhitespaceAndEmptyStringReturnsFalse() { var result = Method_id_449.CheckIfAnagram(" ", ""); Assert.False(result); }
[Fact] public void TestMultipleSameCharacterStringsReturnsTrue() { var result = Method_id_449.CheckIfAnagram("aaa", "aaa"); Assert.True(result); }
[Fact] public void TestDifferentCharacterCountsReturnsFalse() { var result = Method_id_449.CheckIfAnagram("aaabb", "aabb"); Assert.False(result); }

    }
}
