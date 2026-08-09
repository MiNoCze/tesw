using System.ComponentModel.DataAnnotations;

namespace CoreClassLibrary.Entities
{
    public class Model
    {
        [Key]
        public int Id { get; set; }

        public int IdZnacka { get; set; }

        [MaxLength(64)]
        public string Nazev { get; set; } = string.Empty;

        public Znacka Znacka { get; set; } = new Znacka();

        public ICollection<Polozka> Polozky { get; set; } = new List<Polozka>();

        public override bool Equals(object? obj)
        {
            return obj is Model model &&
                   Id == model.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }
    }
}