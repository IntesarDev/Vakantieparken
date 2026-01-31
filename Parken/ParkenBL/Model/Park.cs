using ParkenBL.Exceptions;

namespace ParkenBL.Model
{
    public class Park
    {
        internal Park(int id, string naam, string locatie, List<Faciliteit> faciliteiten)
        {
            Id = id;
            Naam = naam;
            ZetLocatie(locatie);
            ZetFaciliteitenList(faciliteiten);
            Huizen = new List<Huis>();
        }
        public int Id { get; set; }
        public string Naam { get; set; }
        public string Locatie { get; private set; }
        public List<Huis> Huizen { get; set; } 
        public List<Faciliteit> Faciliteiten { get; private set; }


        public void ZetLocatie(string locatie)
        {
            if (string.IsNullOrWhiteSpace(locatie))
            {
                throw new DomeinException("ZetLocatie");
            }
            Locatie = locatie.Trim();
        }
        public void ZetFaciliteitenList(List<Faciliteit> faciliteiten)
        {
            if (faciliteiten == null || faciliteiten.Count == 0)
            {
                throw new DomeinException("ZetFaciliteitenList");
            }
            Faciliteiten = faciliteiten;
        }
   
        
    }
}
