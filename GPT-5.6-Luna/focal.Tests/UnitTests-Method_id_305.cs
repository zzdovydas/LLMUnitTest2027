using Xunit;

namespace focal.Tests
{
    public class Method_id_305Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestGenerateFibForZeroReturnsOne() { var method = new Method_id_305(); var result = method.GenerateFib(0); Assert.Equal(1, result); }
[Fact] void TestGenerateFibForOneReturnsOne() { var method = new Method_id_305(); var result = method.GenerateFib(1); Assert.Equal(1, result); }
[Fact] void TestGenerateFibForTwoReturnsTwo() { var method = new Method_id_305(); var result = method.GenerateFib(2); Assert.Equal(2, result); }
[Fact] void TestGenerateFibForFiveReturnsEight() { var method = new Method_id_305(); var result = method.GenerateFib(5); Assert.Equal(8, result); }

    }
}
