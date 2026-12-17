using Xunit;

namespace focal.Tests
{
    public class Method_id_25Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestMergerParam1ShorterReturnsCorrectArray()
{
    var obj = new Method_id_25();
    var param1 = new int[] { 1 };
    var param2 = new int[] { 2 };
    var result = obj.Merger(param1, param2);
    Assert.Equal(new int[] { 1, 0 }, result);
}
[Fact]
public void TestMergerParam2ShorterReturnsCorrectArray()
{
    var obj = new Method_id_25();
    var param1 = new int[] { 2, 3 };
    var param2 = new int[] { 1 };
    var result = obj.Merger(param1, param2);
    Assert.Equal(new int[] { 1, 2, 3 }, result);
}
[Fact]
public void TestMergerEmptyArraysReturnsEmptyArray()
{
    var obj = new Method_id_25();
    var param1 = new int[0];
    var param2 = new int[0];
    var result = obj.Merger(param1, param2);
    Assert.Empty(result);
}
[Fact]
public void TestMergerParam1EmptyReturnsCorrectArray()
{
    var obj = new Method_id_25();
    var param1 = new int[0];
    var param2 = new int[] { 1 };
    var result = obj.Merger(param1, param2);
    Assert.Equal(new int[] { 0 }, result);
}
[Fact]
public void TestMergerParam2EmptyReturnsCorrectArray()
{
    var obj = new Method_id_25();
    var param1 = new int[] { 1 };
    var param2 = new int[0];
    var result = obj.Merger(param1, param2);
    Assert.Equal(new int[] { 1 }, result);
}

    }
}
