using ParkenBL.Exceptions;

namespace ParkenBL.Model
{
    public class Huis
    {
        internal Huis(int id, string straat, string huisNr, bool isActief, int capaciteit, Park park)
        {
            Reservaties = new List<Reservatie>();
            Id = id;
            ZetStraat(straat);
            ZetHuisNr(huisNr);
            IsActief = isActief;
            ZetCapaciteit(capaciteit);
            ZetPark(park);        
        }
        public int Id { get; set; }
        public string Straat { get; private set; }
        public string HuisNr { get; private set; }
        public bool IsActief { get; set; }
        public int Capaciteit { get; private set; }
        public Park Park { get; private set; }
        public List<Reservatie> Reservaties { get; set; }



        public void ZetPark(Park park)
        {
            if (park == null)
            {
                throw new DomeinException("ZetPark");
            }
            Park = park;
        }
        public void ZetStraat(string straat)
        {
            if (string.IsNullOrWhiteSpace(straat))
            {
                throw new DomeinException("ZetStraat");
            }
            Straat = straat.Trim();
        }
        public void ZetHuisNr(string huisNummer)
        {
            if (string.IsNullOrWhiteSpace(huisNummer))
            {
                throw new DomeinException("ZetHuisNummer");
            }
            HuisNr = huisNummer.Trim();
        }
        public void ZetCapaciteit(int capaciteit)
        {
            if (capaciteit < 1)
            {
                throw new DomeinException("ZetCapaciteit");
            }
            Capaciteit = capaciteit;
        }


    }
}
