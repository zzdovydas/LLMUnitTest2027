using Xunit;

namespace focal.Tests
{
    public class Method_id_350Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNoCommonItemsReturnsZero() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double> { { "A", 1.0 }, { "B", 2.0 } }; var user2 = new Dictionary<string, double> { { "C", 3.0 }, { "D", 4.0 } }; var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void TestEmptyDictionariesReturnsZero() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double>(); var user2 = new Dictionary<string, double>(); var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void TestPerfectPositiveCorrelationReturnsOne() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double> { { "A", 1.0 }, { "B", 2.0 }, { "C", 3.0 } }; var user2 = new Dictionary<string, double> { { "A", 2.0 }, { "B", 4.0 }, { "C", 6.0 } }; var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(1.0, result, 6); }
[Fact] public void TestPerfectNegativeCorrelationReturnsMinusOne() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double> { { "A", 1.0 }, { "B", 2.0 }, { "C", 3.0 } }; var user2 = new Dictionary<string, double> { { "A", 6.0 }, { "B", 4.0 }, { "C", 2.0 } }; var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(-1.0, result, 6); }
[Fact] public void TestConstantRatingsUser1ReturnsZero() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double> { { "A", 3.0 }, { "B", 3.0 }, { "C", 3.0 } }; var user2 = new Dictionary<string, double> { { "A", 1.0 }, { "B", 2.0 }, { "C", 3.0 } }; var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void TestSingleCommonItemReturnsZero() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double> { { "A", 5.0 }, { "B", 1.0 } }; var user2 = new Dictionary<string, double> { { "A", 3.0 }, { "C", 2.0 } }; var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void TestPartialOverlapComputesCorrelation() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double> { { "A", 1.0 }, { "B", 2.0 }, { "C", 3.0 }, { "X", 10.0 } }; var user2 = new Dictionary<string, double> { { "A", 1.0 }, { "B", 3.0 }, { "C", 2.0 }, { "Y", 7.0 } }; var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0.5, result, 6); }
[Fact] public void TestNullUser1ThrowsArgumentNullException() { var instance = new Method_id_350(); var user2 = new Dictionary<string, double> { { "A", 1.0 } }; Assert.Throws<NullReferenceException>(() => instance.CalculateSimilarity(null, user2)); }
[Fact] public void TestNullUser2ThrowsArgumentNullException() { var instance = new Method_id_350(); var user1 = new Dictionary<string, double> { { "A", 1.0 } }; Assert.Throws<ArgumentNullException>(() => instance.CalculateSimilarity(user1, null)); }

    }
}
