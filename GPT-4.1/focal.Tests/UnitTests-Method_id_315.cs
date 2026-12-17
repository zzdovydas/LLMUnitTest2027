using Xunit;

namespace focal.Tests
{
    public class Method_id_315Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsKeithNumber_NegativeInput_ThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_315.IsKeithNumber(-1)); }
[Fact] public void IsKeithNumber_SingleDigitNumber_ReturnsFalse() { var result = Method_id_315.IsKeithNumber(5); Assert.False(result); }
[Fact] public void IsKeithNumber_ValidKeithNumber_ReturnsTrue() { var result = Method_id_315.IsKeithNumber(197); Assert.True(result); }
[Fact] public void IsKeithNumber_NonKeithNumber_ReturnsFalse() { var result = Method_id_315.IsKeithNumber(100); Assert.False(result); }

    }
}
