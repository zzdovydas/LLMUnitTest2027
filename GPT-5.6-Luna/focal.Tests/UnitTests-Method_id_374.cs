using Xunit;

namespace focal.Tests
{
    public class Method_id_374Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestBothArgumentsZeroReturnZero() { var first = 0; var second = 0; var result = Method_id_374.Find(first, second); Assert.Equal(0, result); }
[Fact] void TestSecondArgumentZeroReturnsFirstArgument() { var first = 42; var second = 0; var result = Method_id_374.Find(first, second); Assert.Equal(first, result); }
[Fact] void TestFirstArgumentZeroReturnsSecondArgument() { var first = 0; var second = 42; var result = Method_id_374.Find(first, second); Assert.Equal(second, result); }
[Fact] void TestPositiveEvenArgumentsReturnGreatestCommonDivisor() { var first = 48; var second = 18; var result = Method_id_374.Find(first, second); Assert.Equal(6, result); }
[Fact] void TestNegativeEvenArgumentsReturnGreatestCommonDivisor() { var first = -48; var second = -18; var result = Method_id_374.Find(first, second); Assert.Equal(6, result); }
[Fact] void TestNegativeFirstArgumentWithPositiveSecondArgumentReturnsGreatestCommonDivisor() { var first = -45; var second = 30; var result = Method_id_374.Find(first, second); Assert.Equal(15, result); }
[Fact] void TestPositiveFirstArgumentWithNegativeSecondArgumentReturnsGreatestCommonDivisor() { var first = 45; var second = -30; var result = Method_id_374.Find(first, second); Assert.Equal(15, result); }
[Fact] void TestEvenFirstArgumentAndOddSecondArgumentReturnGreatestCommonDivisor() { var first = 8; var second = 3; var result = Method_id_374.Find(first, second); Assert.Equal(1, result); }
[Fact] void TestOddFirstArgumentAndEvenSecondArgumentReturnGreatestCommonDivisor() { var first = 9; var second = 6; var result = Method_id_374.Find(first, second); Assert.Equal(3, result); }
[Fact] void TestOddArgumentsWithFirstAtLeastSecondReturnGreatestCommonDivisor() { var first = 15; var second = 5; var result = Method_id_374.Find(first, second); Assert.Equal(5, result); }
[Fact] void TestOddArgumentsWithFirstLessThanSecondReturnGreatestCommonDivisor() { var first = 5; var second = 15; var result = Method_id_374.Find(first, second); Assert.Equal(5, result); }
[Fact] void TestMaximumIntegerWithItselfReturnsMaximumInteger() { var first = int.MaxValue; var second = int.MaxValue; var result = Method_id_374.Find(first, second); Assert.Equal(int.MaxValue, result); }
[Fact] void TestMinimumIntegerWithZeroReturnsMinimumInteger() { var first = int.MinValue; var second = 0; var result = Method_id_374.Find(first, second); Assert.Equal(int.MinValue, result); }
[Fact] void TestZeroWithMinimumIntegerReturnsMinimumInteger() { var first = 0; var second = int.MinValue; var result = Method_id_374.Find(first, second); Assert.Equal(int.MinValue, result); }

    }
}
