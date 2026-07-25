using System.ComponentModel.DataAnnotations;

namespace CoreClassLibrary.Entities
{
    public class Znacka
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(64)]
        public string Nazev { get; set; } = string.Empty;

        public ICollection<Model> Modely { get; set; } = new List<Model>();
    }
}
