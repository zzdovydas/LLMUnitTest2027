using Xunit;

namespace focal.Tests
{
    public class Method_id_491Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementArrayReturnsThatElement() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 0, new int[] { 2 }); Assert.Equal(2, result); }
[Fact] public void TestAllWidthsGreaterOrEqualThreeReturnsThree() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 3, 3, 3 }); Assert.Equal(3, result); }
[Fact] public void TestAllWidthsLessThanThreeReturnsMinimum() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 2, new int[] { 2, 1, 2 }); Assert.Equal(1, result); }
[Fact] public void TestMixedWidthsReturnsSmallestInRange() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(1, 3, new int[] { 3, 2, 1, 2 }); Assert.Equal(1, result); }
[Fact] public void TestEntryEqualsExitReturnsWidthAtEntry() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(2, 2, new int[] { 3, 2, 1 }); Assert.Equal(1, result); }
[Fact] public void TestUpdatesTypeWhenSmallerFound() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 3, new int[] { 3, 2, 3, 1 }); Assert.Equal(1, result); }
[Fact] public void TestWidthEqualToTypeThreeFoundReturnsThree() { var instance = new Method_id_491(); int result = instance.TypeOfVehicle(0, 0, new int[] { 3 }); Assert.Equal(3, result); }

    }
}
