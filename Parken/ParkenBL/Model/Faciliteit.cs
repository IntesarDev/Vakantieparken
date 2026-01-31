namespace ParkenBL.Model
{
    public class Faciliteit
    {
        internal Faciliteit(int id, string beschrijving)
        {
            Id = id;
            Beschrijving = beschrijving;
        }
        public int Id { get; set; }
        public string Beschrijving { get; set; }
       
        public override string ToString() //gerbruk het in NieuweReservatieMakenWindow
        {
            return Beschrijving;
        }
    }
}
