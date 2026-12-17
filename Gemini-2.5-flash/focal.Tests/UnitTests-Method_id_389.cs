using Xunit;

namespace focal.Tests
{
    public class Method_id_389Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TestEmptyStringReturnsEmptyString(){string input = "";string expected = "";string actual = Method_id_389.reverseStringRecursively(input);Assert.Equal(expected, actual);}
[Fact]public void TestSingleCharacterStringReturnsSameCharacter(){string input = "a";string expected = "a";string actual = Method_id_389.reverseStringRecursively(input);Assert.Equal(expected, actual);}
[Fact]public void TestMultipleCharacterStringReturnsReversedString(){string input = "hello";string expected = "olleh";string actual = Method_id_389.reverseStringRecursively(input);Assert.Equal(expected, actual);}
[Fact]public void TestStringWithSpacesReturnsReversedString(){string input = "hello world";string expected = "dlrow olleh";string actual = Method_id_389.reverseStringRecursively(input);Assert.Equal(expected, actual);}
[Fact]public void TestStringWithSpecialCharactersReturnsReversedString(){string input = "!@#$";string expected = "$#@!";string actual = Method_id_389.reverseStringRecursively(input);Assert.Equal(expected, actual);}
[Fact]public void TestStringWithNumbersReturnsReversedString(){string input = "12345";string expected = "54321";string actual = Method_id_389.reverseStringRecursively(input);Assert.Equal(expected, actual);}

    }
}
