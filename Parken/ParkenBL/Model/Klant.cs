namespace ParkenBL.Model
{
    public class Klant
    {
        internal Klant(int id, string naam, string adres)
        {
            Id = id;
            Naam = naam;
            Adres = adres;
        }
        public int Id { get; set; }
        public string Naam { get; set; }
        public string Adres { get; set; }      
    }
}
