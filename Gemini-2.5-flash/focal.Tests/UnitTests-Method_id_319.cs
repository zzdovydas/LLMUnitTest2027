using Xunit;

namespace focal.Tests
{
    public class Method_id_319Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsPerfectCubeBinarySearchZeroReturnsTrue(){int number = 0;bool result = Method_id_319.IsPerfectCubeBinarySearch(number);Assert.True(result);}
[Theory][InlineData(1)][InlineData(8)][InlineData(27)][InlineData(64)][InlineData(125)][InlineData(1728)][InlineData(2146689000)]public void IsPerfectCubeBinarySearchPositivePerfectCubesReturnsTrue(int number){bool result = Method_id_319.IsPerfectCubeBinarySearch(number);Assert.True(result);}
[Theory][InlineData(-1)][InlineData(-8)][InlineData(-27)][InlineData(-64)][InlineData(-125)][InlineData(-1728)]public void IsPerfectCubeBinarySearchNegativePerfectCubesReturnsTrue(int number){bool result = Method_id_319.IsPerfectCubeBinarySearch(number);Assert.True(result);}
[Theory][InlineData(2)][InlineData(7)][InlineData(9)][InlineData(26)][InlineData(int.MaxValue)]public void IsPerfectCubeBinarySearchPositiveNonPerfectCubesReturnsFalse(int number){bool result = Method_id_319.IsPerfectCubeBinarySearch(number);Assert.False(result);}
[Theory][InlineData(-2)][InlineData(-7)][InlineData(-9)][InlineData(-26)]public void IsPerfectCubeBinarySearchNegativeNonPerfectCubesReturnsFalse(int number){bool result = Method_id_319.IsPerfectCubeBinarySearch(number);Assert.False(result);}
[Fact] public void IsPerfectCubeBinarySearchMinIntValueReturnsFalse(){int number = int.MinValue;bool result = Method_id_319.IsPerfectCubeBinarySearch(number);Assert.False(result);}

    }
}
