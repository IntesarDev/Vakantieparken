namespace ParkenBL.DTOs
{
    public class ParkInfo
    {
        public ParkInfo(int id, string naam, string locatie)
        {
            Id = id;
            Naam = naam;
            Locatie = locatie;
        }
        public int Id { get; set; }
        public string Naam { get; set; }
        public string Locatie { get; set; }

        public override string ToString() //NieuweReservatieMakenWindow_Faciliteiten + ReservatiesBekijkenWindow + HuizenInOnderhoudZettenWindow
        {
            return $"{Naam} - {Locatie}";
        }
    }
}
