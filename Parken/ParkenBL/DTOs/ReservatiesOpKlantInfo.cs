namespace ParkenBL.DTOs
{
    public class ReservatiesOpKlantInfo
    {
        public ReservatiesOpKlantInfo(int reservatieID, string startDatum, string eindDatum, string parkNaam, string parkLocatie,int huisID, int capaciteit, string adres)
        {
            ReservatieID = reservatieID;
            StartDatum = startDatum;
            EindDatum = eindDatum;
            ParkNaam = parkNaam;
            ParkLocatie = parkLocatie;
            HuisID = huisID;
            HuisAdres = adres;
            Capaciteit = capaciteit;
        }
        public int ReservatieID { get; set; }
        public string StartDatum { get; set; }
        public string EindDatum { get; set; }
        public string ParkNaam { get; set; }
        public string ParkLocatie { get; set; }
        public int HuisID { get; set; }
        public string HuisAdres { get; set; }
        public int Capaciteit { get; set; }

    }
}
