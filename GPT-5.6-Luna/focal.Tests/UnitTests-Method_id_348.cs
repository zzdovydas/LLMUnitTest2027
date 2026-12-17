using Xunit;

namespace focal.Tests
{
    public class Method_id_348Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateEmptyStringsReturnsZero() { var source = ""; var target = ""; var result = Method_id_348.Calculate(source, target); Assert.Equal(0, result); }
[Fact] public void CalculateEmptySourceReturnsTargetLength() { var source = ""; var target = "abc"; var result = Method_id_348.Calculate(source, target); Assert.Equal(3, result); }
[Fact] public void CalculateEmptyTargetReturnsSourceLength() { var source = "abc"; var target = ""; var result = Method_id_348.Calculate(source, target); Assert.Equal(3, result); }
[Fact] public void CalculateIdenticalStringsReturnsZero() { var source = "kitten"; var target = "kitten"; var result = Method_id_348.Calculate(source, target); Assert.Equal(0, result); }
[Fact] public void CalculateDifferentSingleCharactersReturnsOne() { var source = "a"; var target = "b"; var result = Method_id_348.Calculate(source, target); Assert.Equal(1, result); }
[Fact] public void CalculateInsertionReturnsOne() { var source = "cat"; var target = "cats"; var result = Method_id_348.Calculate(source, target); Assert.Equal(1, result); }
[Fact] public void CalculateDeletionReturnsOne() { var source = "cats"; var target = "cat"; var result = Method_id_348.Calculate(source, target); Assert.Equal(1, result); }
[Fact] public void CalculateSubstitutionReturnsOne() { var source = "kitten"; var target = "sitten"; var result = Method_id_348.Calculate(source, target); Assert.Equal(1, result); }
[Fact] public void CalculateMultipleEditsReturnsExpectedDistance() { var source = "kitten"; var target = "sitting"; var result = Method_id_348.Calculate(source, target); Assert.Equal(3, result); }
[Fact] public void CalculateIsCaseSensitive() { var source = "a"; var target = "A"; var result = Method_id_348.Calculate(source, target); Assert.Equal(1, result); }
[Fact] public void CalculateHandlesUnicodeCharacters() { var source = "café"; var target = "cafe"; var result = Method_id_348.Calculate(source, target); Assert.Equal(1, result); }
[Fact] public void CalculateNullSourceThrowsNullReferenceException() { var target = "target"; Assert.Throws<NullReferenceException>(() => Method_id_348.Calculate(null, target)); }
[Fact] public void CalculateNullTargetThrowsNullReferenceException() { var source = "source"; Assert.Throws<NullReferenceException>(() => Method_id_348.Calculate(source, null)); }

    }
}
