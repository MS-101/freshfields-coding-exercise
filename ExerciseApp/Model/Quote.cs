using System;

namespace ExerciseApp.Model
{
    public class Quote
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public InsuranceType InsuranceType { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public decimal Value { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
