using Xunit;

namespace focal.Tests
{
    public class Method_id_320Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsPerfectSquare_NegativeNumber_ReturnsFalse() { var result = Method_id_320.IsPerfectSquare(-4); Assert.False(result); }
[Fact] public void IsPerfectSquare_Zero_ReturnsTrue() { var result = Method_id_320.IsPerfectSquare(0); Assert.True(result); }
[Fact] public void IsPerfectSquare_NonPerfectSquare_ReturnsFalse() { var result = Method_id_320.IsPerfectSquare(2); Assert.False(result); }
[Fact] public void IsPerfectSquare_PerfectSquare_ReturnsTrue() { var result = Method_id_320.IsPerfectSquare(25); Assert.True(result); }
[Fact] public void IsPerfectSquare_LargePerfectSquare_ReturnsTrue() { var result = Method_id_320.IsPerfectSquare(10000); Assert.True(result); }
[Fact] public void IsPerfectSquare_LargeNonPerfectSquare_ReturnsFalse() { var result = Method_id_320.IsPerfectSquare(10001); Assert.False(result); }

    }
}
