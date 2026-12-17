using Xunit;

namespace focal.Tests
{
    public class Method_id_491Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TypeOfVehicleEntryGreaterThanExitReturnsDefaultType(){MethodId491 instance = new MethodId491();int entry = 1;int exit = 0;int[] width = {10, 20, 30};int expected = 3;int actual = instance.TypeOfVehicle(entry, exit, width);Assert.Equal(expected, actual);}
[Fact]public void TypeOfVehicleEntryEqualsExitWidthSmallerReturnsWidthValue(){MethodId491 instance = new MethodId491();int entry = 0;int exit = 0;int[] width = {1};int expected = 1;int actual = instance.TypeOfVehicle(entry, exit, width);Assert.Equal(expected, actual);}
[Fact]public void TypeOfVehicleEntryEqualsExitWidthGreaterOrEqualReturnsDefaultType(){MethodId491 instance = new MethodId491();int entry = 0;int exit = 0;int[] width = {5};int expected = 3;int actual = instance.TypeOfVehicle(entry, exit, width);Assert.Equal(expected, actual);}
[Fact]public void TypeOfVehicleMultipleCyclesAllWidthsGreaterOrEqualReturnsDefaultType(){MethodId491 instance = new MethodId491();int entry = 0;int exit = 2;int[] width = {3, 4, 5};int expected = 3;int actual = instance.TypeOfVehicle(entry, exit, width);Assert.Equal(expected, actual);}
[Fact]public void TypeOfVehicleMultipleCyclesAllWidthsSmallerReturnsSmallestWidth(){MethodId491 instance = new MethodId491();int entry = 0;int exit = 2;int[] width = {2, 1, 0};int expected = 0;int actual = instance.TypeOfVehicle(entry, exit, width);Assert.Equal(expected, actual);}
[Fact]public void TypeOfVehicleMultipleCyclesFindsMinimumWidth(){MethodId491 instance = new MethodId491();int entry = 0;int exit = 4;int[] width = {3, 1, 5, 0, 2};int expected = 0;int actual = instance.TypeOfVehicle(entry, exit, width);Assert.Equal(expected, actual);}
[Fact]public void TypeOfVehicleMultipleCyclesMinimumIsDefaultReturnsDefault(){MethodId491 instance = new MethodId491();int entry = 0;int exit = 2;int[] width = {5, 3, 4};int expected = 3;int actual = instance.TypeOfVehicle(entry, exit, width);Assert.Equal(expected, actual);}
[Fact]public void TypeOfVehicleWidthArrayTooShortThrowsIndexOutOfRangeException(){MethodId491 instance = new MethodId491();int entry = 0;int exit = 2;int[] width = {1, 2};Assert.Throws<IndexOutOfRangeException>(() => instance.TypeOfVehicle(entry, exit, width));}

    }
}
