using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreClassLibrary.Entities
{
    public class Polozka
    {
        [Key]
        public int Id { get; set; }

        public int IdModel { get; set; }

        public int IdDatum { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cena { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Dph { get; set; }

        public Model Model { get; set; } = new Model();

        public Datum Datum { get; set; } = new Datum();

        public override bool Equals(object? obj)
        {
            return obj is Polozka polozka &&
                   Id == polozka.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }
    }
}