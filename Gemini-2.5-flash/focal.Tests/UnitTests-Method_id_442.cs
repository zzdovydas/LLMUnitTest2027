using Xunit;

namespace focal.Tests
{
    public class Method_id_442Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsHappyTestReturnsTrueForOne() { int n = 1; bool result = Method_id_442.IsHappy(n); Assert.True(result); }
[Fact] public void IsHappyTestReturnsTrueForSeven() { int n = 7; bool result = Method_id_442.IsHappy(n); Assert.True(result); }
[Fact] public void IsHappyTestReturnsTrueForHappyNumberNineteen() { int n = 19; bool result = Method_id_442.IsHappy(n); Assert.True(result); }
[Fact] public void IsHappyTestReturnsFalseForSmallUnhappyNumberTwo() { int n = 2; bool result = Method_id_442.IsHappy(n); Assert.False(result); }
[Fact] public void IsHappyTestReturnsFalseForUnhappyNumberTwenty() { int n = 20; bool result = Method_id_442.IsHappy(n); Assert.False(result); }
[Fact] public void IsHappyTestReturnsFalseForLargeUnhappyNumberNineNineNine() { int n = 999; bool result = Method_id_442.IsHappy(n); Assert.False(result); }

    }
}
