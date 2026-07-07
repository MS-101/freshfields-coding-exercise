using System;
using ExerciseApp.Service;
using Xunit;

namespace ExerciseApp.Tests
{
    public class QuoteServiceTests
    {
        [Fact]
        public void WhenDetailsAreProvided_AQuoteIsProduced()
        {
            var qs = new QuoteService();

            var quoteResult = qs.PerformQuote(new Model.QuoteRequest 
            {
                DateOfBirth = DateTime.Now.Date.AddYears(-30),
                InsuranceType = Model.InsuranceType.FullyComprehensive, 
                Make = "Ford", 
                Model = "Focus"
            });
            Assert.Equal(200, quoteResult);

            var quoteResult2 = qs.PerformQuote(new Model.QuoteRequest
            {
                DateOfBirth = DateTime.Now.Date.AddYears(-30),
                InsuranceType = Model.InsuranceType.ThirdPartyOnly,
                Make = "Audi",
                Model = "A3"
            });
            Assert.Equal(250, quoteResult2);

            var tooYoungResult = qs.PerformQuote(new Model.QuoteRequest
            {
                DateOfBirth = DateTime.Now.Date.AddYears(-15),
                InsuranceType = Model.InsuranceType.FullyComprehensive,
                Make = "Ford",
                Model = "Focus"
            });
            Assert.Equal(-1, tooYoungResult);

            var tooOldResult = qs.PerformQuote(new Model.QuoteRequest
            {
                DateOfBirth = DateTime.Now.Date.AddYears(-100),
                InsuranceType = Model.InsuranceType.FullyComprehensive,
                Make = "Ford",
                Model = "Focus"
            });
            Assert.Equal(-1, tooOldResult);
        }

    }
}
