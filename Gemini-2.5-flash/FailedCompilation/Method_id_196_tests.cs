using Xunit;

namespace focal.Tests
{
    public class Method_id_196Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEqualsReturnsTrueForIdenticalDates() { MethodId196 instance = new MethodId196(); string d1 = "01/01/2023"; string d2 = "01/01/2023"; bool result = instance.equals(d1, d2); Assert.True(result); }
[Fact] public void TestEqualsReturnsFalseForDifferentDays() { MethodId196 instance = new MethodId196(); string d1 = "01/01/2023"; string d2 = "02/01/2023"; bool result = instance.equals(d1, d2); Assert.False(result); }
[Fact] public void TestEqualsReturnsFalseForDifferentMonths() { MethodId196 instance = new MethodId196(); string d1 = "01/01/2023"; string d2 = "01/02/2023"; bool result = instance.equals(d1, d2); Assert.False(result); }
[Fact] public void TestEqualsReturnsFalseForDifferentYears() { MethodId196 instance = new MethodId196(); string d1 = "01/01/2023"; string d2 = "01/01/2024"; bool result = instance.equals(d1, d2); Assert.False(result); }
[Fact] public void TestEqualsReturnsFalseForMultipleDifferences() { MethodId196 instance = new MethodId196(); string d1 = "01/01/2023"; string d2 = "10/11/2025"; bool result = instance.equals(d1, d2); Assert.False(result); }
[Fact] public void TestEqualsHandlesLeadingZerosCorrectly() { MethodId196 instance = new MethodId196(); string d1 = "05/09/2023"; string d2 = "05/09/2023"; bool result = instance.equals(d1, d2); Assert.True(result); }
[Fact] public void TestEqualsReturnsFalseForDifferentDaysWithLeadingZeros() { MethodId196 instance = new MethodId196(); string d1 = "05/09/2023"; string d2 = "06/09/2023"; bool result = instance.equals(d1, d2); Assert.False(result); }

    }
}
