using ParkenBL.Exceptions;
using ParkenBL.Model;

namespace TestDomein
{
    public class UnitTest_Park
    {
        [Fact]
        public void ZetFaciliteitenList_Valid()
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad")};
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);
            Assert.Equal(park.Faciliteiten.Count, faciliteiten1.Count);

            List<Faciliteit> faciliteiten2 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad"), new Faciliteit(2, "Binnen Zwembad"), new Faciliteit(3, "Picknick weide") };
            park.ZetFaciliteitenList(faciliteiten2);
            Assert.Equal(park.Faciliteiten.Count, faciliteiten2.Count);
        }



        [Fact]
        public void ZetFaciliteitenList_Invalid()
        {
            List<Faciliteit> faciliteitenBasis = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteitenBasis);

            List<Faciliteit> faciliteiten1 = null;
            Assert.Throws<DomeinException>(() => park.ZetFaciliteitenList(faciliteiten1));

            List<Faciliteit> faciliteiten2 = new();
            Park park2 = new Park(1, "Sail Park", "Oostende", faciliteitenBasis);
            Assert.Throws<DomeinException>(() => park2.ZetFaciliteitenList(faciliteiten2));
        }




        [Fact]
        public void ZetLocatie_Valid()
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);

            park.ZetLocatie("Gent");
            Assert.Equal("Gent",park.Locatie);
        }




        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ZetLocatie_InValid(string locatie)
        {
            List<Faciliteit> faciliteiten1 = new List<Faciliteit>() { new Faciliteit(1, "Buiten zwembad") };
            Park park = new Park(1, "Sail Park", "Oostende", faciliteiten1);

            Assert.Throws<DomeinException>(() => park.ZetLocatie(locatie));
        }
    }

}

