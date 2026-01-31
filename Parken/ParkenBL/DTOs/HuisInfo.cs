namespace ParkenBL.DTOs
{
    public class HuisInfo
    {
        public HuisInfo(int id, string straat, string huisNr, bool isActief, int capaciteit)
        {   
            Id = id;
            Straat= straat;
            HuisNr = huisNr;
            IsActief = isActief;
            Capaciteit  = capaciteit;
        }
        public int Id { get; set; }
        public string Straat { get; set; }
        public string HuisNr { get; set; }
        public bool IsActief { get; set; }
        public int Capaciteit { get; set; }

        public override string ToString()
        {
            return $"{Straat} {HuisNr}";
        }
    }
}
