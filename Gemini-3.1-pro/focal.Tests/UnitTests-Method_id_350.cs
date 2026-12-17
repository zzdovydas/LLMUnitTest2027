using Xunit;

namespace focal.Tests
{
    public class Method_id_350Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNoCommonItemsReturnsZero() { var methodClass = new Method_id_350(); var user1 = new Dictionary<string, double> { { "item1", 5.0 } }; var user2 = new Dictionary<string, double> { { "item2", 4.0 } }; var result = methodClass.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void TestPerfectPositiveCorrelationReturnsOne() { var methodClass = new Method_id_350(); var user1 = new Dictionary<string, double> { { "item1", 1.0 }, { "item2", 2.0 }, { "item3", 3.0 } }; var user2 = new Dictionary<string, double> { { "item1", 2.0 }, { "item2", 4.0 }, { "item3", 6.0 } }; var result = methodClass.CalculateSimilarity(user1, user2); Assert.Equal(1.0, result, 5); }
[Fact] public void TestPerfectNegativeCorrelationReturnsMinusOne() { var methodClass = new Method_id_350(); var user1 = new Dictionary<string, double> { { "item1", 1.0 }, { "item2", 2.0 }, { "item3", 3.0 } }; var user2 = new Dictionary<string, double> { { "item1", 3.0 }, { "item2", 2.0 }, { "item3", 1.0 } }; var result = methodClass.CalculateSimilarity(user1, user2); Assert.Equal(-1.0, result, 5); }
[Fact] public void TestZeroDenominatorReturnsZero() { var methodClass = new Method_id_350(); var user1 = new Dictionary<string, double> { { "item1", 5.0 }, { "item2", 5.0 }, { "item3", 5.0 } }; var user2 = new Dictionary<string, double> { { "item1", 4.0 }, { "item2", 4.0 }, { "item3", 4.0 } }; var result = methodClass.CalculateSimilarity(user1, user2); Assert.Equal(0.0, result); }
[Fact] public void TestEmptyDictionariesReturnsZero() { var methodClass = new Method_id_350(); var user1 = new Dictionary<string, double>(); var user2 = new Dictionary<string, double>(); var result = methodClass.CalculateSimilarity(user1, user2); Assert.Equal(0.0, result); }

    }
}
