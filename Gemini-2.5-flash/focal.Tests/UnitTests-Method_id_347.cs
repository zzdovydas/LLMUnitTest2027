using Xunit;

namespace focal.Tests
{
    public class Method_id_347Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void ValidateCoinsArrayThrowsExceptionForEmptyArray(){int[] coinsArray = new int[]{};var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray));Assert.Contains("Coins array cannot be empty coinsAsArray.", exception.Message);}
[Fact]public void ValidateCoinsArrayThrowsExceptionWhenOneIsMissing(){int[] coinsArray = new int[]{2,5,10};var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray));Assert.Contains("Coins array must contain coin 1 coinsAsArray.", exception.Message);}
[Fact]public void ValidateCoinsArrayThrowsExceptionWhenContainsZero(){int[] coinsArray = new int[]{1,5,0};var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray));Assert.Contains("coinsAsArray cannot contain numbers less than or equal to zero", exception.Message);}
[Fact]public void ValidateCoinsArrayThrowsExceptionWhenContainsNegative(){int[] coinsArray = new int[]{1,5,-2};var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray));Assert.Contains("coinsAsArray cannot contain numbers less than or equal to zero", exception.Message);}
[Fact]public void ValidateCoinsArrayThrowsExceptionWhenContainsDuplicates(){int[] coinsArray = new int[]{1,5,5,10};var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray));Assert.Contains("Coins array cannot contain duplicates coinsAsArray.", exception.Message);}
[Fact]public void ValidateCoinsArrayDoesNotThrowExceptionForValidArray(){int[] coinsArray = new int[]{1,5,10,25};var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coinsArray));Assert.Null(exception);}
[Fact]public void ValidateCoinsArrayDoesNotThrowExceptionForSingleCoinOne(){int[] coinsArray = new int[]{1};var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coinsArray));Assert.Null(exception);}

    }
}
