using Xunit;

namespace focal.Tests
{
    public class Method_id_350Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateSimilarityNoCommonItemsReturnsZero() { var user1 = new Dictionary<string,double>{{"A",1.0},{"B",2.0}}; var user2 = new Dictionary<string,double>{{"C",2.0},{"D",4.0}}; var instance = new Method_id_350(); var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void CalculateSimilarityOneCommonItemReturnsZeroDueToZeroDenominator() { var user1 = new Dictionary<string,double>{{"A",3.0},{"B",5.0}}; var user2 = new Dictionary<string,double>{{"A",2.0},{"C",4.0}}; var instance = new Method_id_350(); var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void CalculateSimilarityMultipleCommonItemsValidCalculation() { var user1 = new Dictionary<string,double>{{"A",1.0},{"B",2.0},{"C",3.0}}; var user2 = new Dictionary<string,double>{{"A",2.0},{"B",4.0},{"C",6.0}}; var instance = new Method_id_350(); var result = instance.CalculateSimilarity(user1, user2); Assert.True(Math.Abs(result-0.9819805)<1e-6); }
[Fact] public void CalculateSimilarityAllIdenticalRatingsReturnsZero() { var user1 = new Dictionary<string,double>{{"A",5.0},{"B",5.0},{"C",5.0}}; var user2 = new Dictionary<string,double>{{"A",5.0},{"B",5.0},{"C",5.0}}; var instance = new Method_id_350(); var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void CalculateSimilarityAllZeroRatingsReturnsZero() { var user1 = new Dictionary<string,double>{{"A",0.0},{"B",0.0},{"C",0.0}}; var user2 = new Dictionary<string,double>{{"A",0.0},{"B",0.0},{"C",0.0}}; var instance = new Method_id_350(); var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }
[Fact] public void CalculateSimilarityNegativePositiveRatings() { var user1 = new Dictionary<string,double>{{"A",-1.0},{"B",0.0},{"C",1.0}}; var user2 = new Dictionary<string,double>{{"A",1.0},{"B",0.0},{"C",-1.0}}; var instance = new Method_id_350(); var result = instance.CalculateSimilarity(user1, user2); Assert.True(Math.Abs(result+1.0)<1e-10); }
[Fact] public void CalculateSimilarityEmptyInputsReturnsZero() { var user1 = new Dictionary<string,double>(); var user2 = new Dictionary<string,double>(); var instance = new Method_id_350(); var result = instance.CalculateSimilarity(user1, user2); Assert.Equal(0, result); }

    }
}
