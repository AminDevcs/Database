using Novin.Library.Backend.API.Entities.Base;

namespace Novin.Library.Backend.API.Entities
{
    public class Book:Thing
    {
        public string? Title { get; set; }
        public string? Writer { get; set; }
        public double Price { get; set; }   
    }
}
