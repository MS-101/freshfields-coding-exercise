using ExerciseApp.Model;
using ExerciseApp.Repositories;
using System;
using System.Collections.Generic;

namespace ExerciseApp.Service
{
    public class QuoteService
    {
        private readonly QuoteRepository _quoteRepo;

        public QuoteService(QuoteRepository repo)
        {
            _quoteRepo = repo;
        }

        public QuoteDetail GetQuoteDetail()
        {
            var quoteDetail = new QuoteDetail();

            quoteDetail.Makes.Add("Ford");
            quoteDetail.Makes.Add("Audi");
            quoteDetail.Makes.Add("BMW");

            var modelSpec = new ModelSpec { Make = "Ford" };
            modelSpec.Models.AddRange(new []{ "Fiesta", "Focus", "Puma", "S Max" });
            quoteDetail.Models.Add(modelSpec);

            modelSpec = new ModelSpec { Make = "Audi" };
            modelSpec.Models.AddRange(new[] { "A3", "A4", "A5" });
            quoteDetail.Models.Add(modelSpec);

            modelSpec = new ModelSpec { Make = "BMW" };
            modelSpec.Models.AddRange(new[] { "X5", "3 Series", "5 Series" });
            quoteDetail.Models.Add(modelSpec);

            return quoteDetail;
        }

        public decimal PerformQuote(QuoteRequest request)
        {
            var today = DateTime.Today;
            var age = today.Year - request.DateOfBirth.Value.Year;
            if (request.DateOfBirth.Value.Date > today.AddYears(-age)) age--;

            if (age < 17 || age > 80)
                return -1;

            var quoteValue = request.InsuranceType switch
            {
                InsuranceType.FullyComprehensive => request.Make switch
                {
                    "Ford" => 200,
                    "BMW" => request.Model switch
                    {
                        "X5" => 500,
                        _ => 400,
                    },
                    _ => 300,
                },

                InsuranceType.ThirdPartyFireAndTheft => request.Make switch
                {
                    "Ford" => 180,
                    "BMW" => request.Model switch
                    {
                        "X5" => 510,
                        _ => 400,
                    },
                    _ => 300,
                },

                InsuranceType.ThirdPartyOnly => request.Make switch
                {
                    "Ford" => 180,
                    "Audi" => 250,
                    _ => 300,
                },

                _ => 0
            };

            var quote = new Quote
            {
                Make = request.Make,
                Model = request.Model,
                InsuranceType = request.InsuranceType.Value,
                DateOfBirth = request.DateOfBirth.Value,
                Value = quoteValue
            };

            _quoteRepo.Add(quote);

            return quoteValue;
        }

        public List<Quote> GetStoredQuotes()
        {
            return _quoteRepo.GetAll();
        }
    }
}
