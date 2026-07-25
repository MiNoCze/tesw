using System.ComponentModel.DataAnnotations;

namespace CoreClassLibrary.Entities
{
    public class Polozka
    {
        [Key]
        public int Id { get; set; }

        public int IdModel { get; set; }

        public int IdDatum { get; set; }

        public decimal Cena { get; set; }

        public decimal Dph { get; set; }

        public Model Model { get; set; } = new Model();

        public Datum Datum { get; set; } = new Datum();
    }
}