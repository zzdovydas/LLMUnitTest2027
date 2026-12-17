using Xunit;

namespace focal.Tests
{
    public class Method_id_348Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateEmptyStringsReturnsZero() { string source = ""; string target = ""; int result = Method_id_348.Calculate(source, target); Assert.Equal(0, result); }
[Fact] public void CalculateEmptySourceReturnsTargetLength() { string source = ""; string target = "abc"; int result = Method_id_348.Calculate(source, target); Assert.Equal(3, result); }
[Fact] public void CalculateEmptyTargetReturnsSourceLength() { string source = "abc"; string target = ""; int result = Method_id_348.Calculate(source, target); Assert.Equal(3, result); }
[Fact] public void CalculateIdenticalStringsReturnsZero() { string source = "kitten"; string target = "kitten"; int result = Method_id_348.Calculate(source, target); Assert.Equal(0, result); }
[Fact] public void CalculateSubstitutionReturnsDistance() { string source = "kitten"; string target = "sitten"; int result = Method_id_348.Calculate(source, target); Assert.Equal(1, result); }
[Fact] public void CalculateComplexDifferenceReturnsDistance() { string source = "kitten"; string target = "sitting"; int result = Method_id_348.Calculate(source, target); Assert.Equal(3, result); }
[Fact] public void CalculateNullSourceThrowsNullReferenceException() { string source = null; string target = "abc"; Assert.Throws<NullReferenceException>(() => Method_id_348.Calculate(source, target)); }
[Fact] public void CalculateNullTargetThrowsNullReferenceException() { string source = "abc"; string target = null; Assert.Throws<NullReferenceException>(() => Method_id_348.Calculate(source, target)); }

    }
}
