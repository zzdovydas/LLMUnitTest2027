using Xunit;

namespace focal.Tests
{
    public class Method_id_377Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TestPositiveBaseAndPowerZeroReturnsOne(){int @base=5;int power=0;int expected=1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestNegativeBaseAndPowerZeroReturnsOne(){int @base=-5;int power=0;int expected=1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestZeroBaseAndPowerZeroReturnsOne(){int @base=0;int power=0;int expected=1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestPositiveBaseAndPowerOneReturnsBase(){int @base=7;int power=1;int expected=7;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestNegativeBaseAndPowerOneReturnsBase(){int @base=-7;int power=1;int expected=-7;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestZeroBaseAndPositivePowerReturnsZero(){int @base=0;int power=5;int expected=0;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestPositiveBaseEvenPowerReturnsCorrectResult(){int @base=2;int power=4;int expected=16;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestPositiveBaseOddPowerReturnsCorrectResult(){int @base=2;int power=3;int expected=8;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestNegativeBaseEvenPowerReturnsPositiveResult(){int @base=-2;int power=4;int expected=16;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestNegativeBaseOddPowerReturnsNegativeResult(){int @base=-2;int power=3;int expected=-8;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestOneBaseAnyPositivePowerReturnsOne(){int @base=1;int power=100;int expected=1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestNegativeOneBaseEvenPowerReturnsOne(){int @base=-1;int power=100;int expected=1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestNegativeOneBaseOddPowerReturnsNegativeOne(){int @base=-1;int power=101;int expected=-1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestLargerPositiveBaseAndPowerReturnsCorrectResult(){int @base=3;int power=5;int expected=243;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestPositiveBaseNegativePowerReturnsZeroDueToIntDivision(){int @base=2;int power=-2;int expected=0;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestNegativeBaseNegativePowerReturnsZeroDueToIntDivision(){int @base=-2;int power=-2;int expected=0;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestBaseOneNegativePowerReturnsOne(){int @base=1;int power=-5;int expected=1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestBaseNegativeOneNegativeEvenPowerReturnsOne(){int @base=-1;int power=-4;int expected=1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestBaseNegativeOneNegativeOddPowerReturnsNegativeOne(){int @base=-1;int power=-3;int expected=-1;int actual=Method_id_377.BySquaring(@base,power);Assert.Equal(expected,actual);}
[Fact]public void TestZeroBaseNegativePowerThrowsDivideByZeroException(){int @base=0;int power=-1;Assert.Throws<System.DivideByZeroException>(()=>Method_id_377.BySquaring(@base,power));}

    }
}
