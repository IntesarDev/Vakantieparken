namespace ParkenBL.DTOs
{
    public class ReservatiesOpParkEnPeriodeInfo
    {
        public ReservatiesOpParkEnPeriodeInfo(int reservatieID, string startDatum, string eindDatum, int klantID, string klantNaam, int huisID, string huisAdres, int capaciteit)
        {
            ReservatieID = reservatieID;
            KlantID = klantID;
            KlantNaam = klantNaam;
            HuisID = huisID;
            HuisAdres = huisAdres;
            Capaciteit = capaciteit;
            StartDatum = startDatum;
            EindDatum = eindDatum;
        }
        public int ReservatieID { get; set; }
        public string StartDatum { get; set; }
        public string EindDatum { get; set; }
        public int KlantID { get; set; }
        public string KlantNaam { get; set; }
        public int HuisID { get; set; }
        public string HuisAdres { get; set; }
        public int Capaciteit { get; set; }
    
    }
}
