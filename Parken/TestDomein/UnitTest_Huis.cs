using ParkenBL.Exceptions;
using ParkenBL.Model;

namespace TestDomein
{
    public class UnitTest_Huis
    {
        [Fact]
        public void ZetStraat_Valid()
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1,"klinkKoter", "50", true, 2, park);

            huis.ZetStraat("Damport");
            Assert.Equal("Damport", huis.Straat);
        }


        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ZetStraat_InValid(string straat)
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1, "klinkKoter", "50", true, 2, park);

            Assert.Throws<DomeinException>(() => huis.ZetStraat(straat));
        }



        [Fact]
        public void ZetHuisNr_Valid()
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1, "klinkKoter", "50", true, 2, park);

            huis.ZetHuisNr("50");
            Assert.Equal("50", huis.HuisNr);
        }



        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ZetHuisNr_InValid(string huisNummer)
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1, "klinkKoter", "50", true, 2, park);

            Assert.Throws<DomeinException>(() => huis.ZetHuisNr(huisNummer));
        }



        [Fact]
        public void ZetCapaciteit_Valid()
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1, "klinkKoter", "50", true, 2, park);

            huis.ZetCapaciteit(3);
            Assert.Equal(3, huis.Capaciteit);
        }



        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        public void ZetCapaciteit_InValid(int capaciteit)
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1, "klinkKoter", "50", true, 2, park);

            Assert.Throws<DomeinException>(() => huis.ZetCapaciteit(capaciteit));
        }




        [Fact]
        public void ZetPark_Valid()
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1, "klinkKoter", "50", true, 2, park);

            Park park2 = new Park(2, "Gent park", "Gent", faciliteiten1);

            huis.ZetPark(park2);
            Assert.Equal(2, huis.Park.Id);
            Assert.Equal("Gent park", huis.Park.Naam);
            Assert.Equal("Gent", huis.Park.Locatie);
        }




        [Fact]
        public void ZetPark_InValid()
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Huis huis = new Huis(1, "klinkKoter", "50", true, 2, park);

            Assert.Throws<DomeinException>(() => huis.ZetPark(null));
        }
    }
}
