namespace ParkenBL.Model
{
    public class Reservatie
    {
        internal Reservatie(int id, DateTime startDatum, DateTime eindDatum, Klant klant)
        {
            Id = id;
            StartDatum = startDatum;
            EindDatum = eindDatum;
            Klant = klant;
            IsGeaffecteerd = false;
        }
        public int Id { get; set; }
        public DateTime StartDatum { get; set; }
        public DateTime EindDatum { get; set; }
        public Klant Klant { get; set; }
        public bool IsGeaffecteerd { get; set; }      
    }
}
