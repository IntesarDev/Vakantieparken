using ParkenBL.DTOs;
using ParkenBL.Model;

namespace ParkenBL.Interfaces
{
    public interface IParkenRepository
    {
        void SchrijfAlleBestandenInDataBank((List<Park> parken, List<Klant> klanten) bestandenData);


        bool HeeftKlant(string klantNaam);
        List<Klant> LeesKlantenVolgensNaam(string klantNaam);
        List<ReservatiesOpKlantInfo> LeesReservatiesVolgensKlantId(int klantID);
        List<ParkInfo> LeesParken();
        List<ReservatiesOpParkEnPeriodeInfo> LeesReservatiesOpParkEnPeriod(int parkID, DateTime startDatum, DateTime eindDatum);
        List<HuisInfo> LeesActieveHuizenVolgensParkId(int parkId);
        List<Reservatie> LeesReservatiesVolgensHuisId(int huisID);
        void MaakReservaiesGeffecteerdEnMaakHuisNietActief(int huisID, List<Reservatie> reservaties);
        List<GeaffecteerdeReservatieInfo> LeesGeffecteerdReservatis();
        List<Faciliteit> LeesAlleFaciliteiten();
        List<int> LeesDeMaxVanCapaciteitenOpParkId(int parkId); // Als nieuw park toevoegen met andere huizen capaciteiten.
        List<HuisInfo> LeesAlleBeschikbareHuizen(int parkId, int aantalPersonen, DateTime startDatum, DateTime eindDatum);
        void SchrijfNieuweReservatie(int klantId, DateTime startDatum, DateTime eindDatum, int huisId);
        List<ParkInfo> LeesParksVolgensFaciliteiten(List<Faciliteit> faciliteiten);

    }
}
