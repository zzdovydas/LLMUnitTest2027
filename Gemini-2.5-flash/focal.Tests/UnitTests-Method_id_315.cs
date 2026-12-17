using Xunit;

namespace focal.Tests
{
    public class Method_id_315Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsKeithNumberThrowsArgumentExceptionForNegativeNumber() { Assert.Throws<ArgumentException>(() => Method_id_315.IsKeithNumber(-1)); }
[Fact] public void IsKeithNumberThrowsIndexOutOfRangeExceptionForZero() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_315.IsKeithNumber(0)); }
[Fact] public void IsKeithNumberReturnsTrueForSingleDigitNumber() { bool result = Method_id_315.IsKeithNumber(7); Assert.True(result); }
[Fact] public void IsKeithNumberReturnsTrueForKeithNumber14() { bool result = Method_id_315.IsKeithNumber(14); Assert.True(result); }
[Fact] public void IsKeithNumberReturnsTrueForKeithNumber19() { bool result = Method_id_315.IsKeithNumber(19); Assert.True(result); }
[Fact] public void IsKeithNumberReturnsTrueForKeithNumber197() { bool result = Method_id_315.IsKeithNumber(197); Assert.True(result); }

    }
}
