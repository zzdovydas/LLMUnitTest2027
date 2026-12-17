using Xunit;

namespace focal.Tests
{
    public class Method_id_491Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMinWidthIsOneReturnsOne() { var obj = new Method_id_491(); int entry = 0; int exit = 3; int[] width = new int[] { 2, 3, 1, 2, 3 }; int result = obj.TypeOfVehicle(entry, exit, width); Assert.Equal(1, result); }
[Fact] public void TestMinWidthIsTwoReturnsTwo() { var obj = new Method_id_491(); int entry = 1; int exit = 4; int[] width = new int[] { 1, 2, 3, 2, 3 }; int result = obj.TypeOfVehicle(entry, exit, width); Assert.Equal(2, result); }
[Fact] public void TestAllWidthsGreaterThanThreeReturnsThree() { var obj = new Method_id_491(); int entry = 0; int exit = 2; int[] width = new int[] { 5, 6, 7 }; int result = obj.TypeOfVehicle(entry, exit, width); Assert.Equal(3, result); }
[Fact] public void TestEntryEqualsExitReturnsCurrentWidth() { var obj = new Method_id_491(); int entry = 2; int exit = 2; int[] width = new int[] { 3, 3, 1, 2, 1 }; int result = obj.TypeOfVehicle(entry, exit, width); Assert.Equal(1, result); }
[Fact] public void TestEntryGreaterThanExitReturnsThree() { var obj = new Method_id_491(); int entry = 5; int exit = 2; int[] width = new int[] { 1, 1, 1, 1, 1, 1, 1 }; int result = obj.TypeOfVehicle(entry, exit, width); Assert.Equal(3, result); }

    }
}
