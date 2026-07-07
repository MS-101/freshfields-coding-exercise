using ExerciseApp.Model;
using System.Collections.Generic;

namespace ExerciseApp.Repositories
{
    public class QuoteRepository
    {
        private readonly List<Quote> _quotes = [];

        public void Add(Quote quote)
        {
            _quotes.Add(quote);
        }

        public List<Quote> GetAll()
        {
            return _quotes;
        }
    }
}
