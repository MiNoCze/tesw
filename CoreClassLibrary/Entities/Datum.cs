using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreClassLibrary.Entities
{
    public class Datum
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "Date")]
        public DateTime Hodnota { get; set; }
        
        public bool Vikend { get; set; }
        
        public ICollection<Polozka> Polozky { get; set; } = new List<Polozka>();

        public override bool Equals(object? obj)
        {
            return obj is Datum datum &&
                   Id == datum.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }
    }
}
