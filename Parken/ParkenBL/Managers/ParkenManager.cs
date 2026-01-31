using ParkenBL.DTOs;
using ParkenBL.Exceptions;
using ParkenBL.Interfaces;
using ParkenBL.Model;

namespace ParkenBL.Managers
{
    public class ParkenManager
    {
        private IParkenRepository _parkenRepository;
        public ParkenManager(IParkenRepository parkenRepository)
        {
            _parkenRepository = parkenRepository;
        }



        //gefcteerdeReservaties
        public List<GeaffecteerdeReservatieInfo> GeefGeaffecteerdeReservaties()
        {
            try
            {
                return _parkenRepository.LeesGeffecteerdReservatis();
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefGeaffecteerdeReservaties", ex);
            }
        }







        //gezamlijk 1_2 MaakNieuweReservatie
        public bool HeeftKlant(string klantNaam)
        {
            try
            {
                return _parkenRepository.HeeftKlant(klantNaam);
            }
            catch(Exception ex)
            {
                throw new ManagerException("HeeftKlant", ex);
            }
        }
        public List<Klant> GeefKlantenVolgensNaam(string klantName)
        {
            try
            {
                return _parkenRepository.LeesKlantenVolgensNaam(klantName);
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefKlantenVolgensNaam", ex);
            }
        }
        public List<int> GeefDeMaxVanCapaciteitenVolgensParkId(int parkId)
        {
            try
            {
                return _parkenRepository.LeesDeMaxVanCapaciteitenOpParkId(parkId);
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefDeMaxVanCapaciteitenVolgensParkId", ex);
            }
        }
        public List<HuisInfo> GeefAlleBeschikbareHuizen(int parkId, int aantalPersonen, DateTime startDatum, DateTime eindDatum)
        {
            try
            {

                return _parkenRepository.LeesAlleBeschikbareHuizen(parkId, aantalPersonen, startDatum, eindDatum);
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefAlleBeschikbareHuizen", ex);
            }
        }
        public void VoegNieuweReservatieToe(int klantId, DateTime startDatum, DateTime eindDatum, int huisId)
        {
            try
            {
                _parkenRepository.SchrijfNieuweReservatie(klantId, startDatum, eindDatum, huisId);
            }
            catch (Exception ex)
            {
                throw new ManagerException("VoegNieuweReservatieToe", ex);
            }
        }

        //tabItem1 MaakNieuweReservatie
        public List<ParkInfo> GeefParken()
        {
            try
            {
                return _parkenRepository.LeesParken();
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefParken", ex);
            }
        }

        //tabItem2 MaakNieuweReservatie
        public List<Faciliteit> GeefAlleFaciliteiten()
        {
            try
            {
                return _parkenRepository.LeesAlleFaciliteiten();
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefAlleFaciliteiten", ex);
            }
        }
        public List<ParkInfo> GeefParkenVolgensFaciliteiten(List<Faciliteit> faciliteiten)
        {
            try
            {
                return _parkenRepository.LeesParksVolgensFaciliteiten(faciliteiten);
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefParkenVolgensFaciliteiten", ex);
            }
        }






        //HuizenInOnderhoudZettenWindow
        public List<HuisInfo> GeefActieveHuizenVolgensParkId(int parkId)
        {
            try
            {
                return _parkenRepository.LeesActieveHuizenVolgensParkId(parkId);
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefActieveHuizenVolgensParkId", ex);
            }
        }
        public List<Reservatie> GeefReservatiesVolgensHuisID(int huisID)
        {
            try
            {
                return _parkenRepository.LeesReservatiesVolgensHuisId(huisID);
            }
            catch (Exception ex)
            {
                throw new ManagerException("GeefReservatiesVolgensHuisID", ex);
            }
        }
        public void MaakReservatiesGeaffecteerdEnHuisNietActief(int huisID, List<Reservatie> reservaties)
        {
            try
            {
                _parkenRepository.MaakReservaiesGeffecteerdEnMaakHuisNietActief(huisID, reservaties);
            }
            catch (Exception ex)
            {
                throw new ManagerException("MaakReservatiesGeaffecteerdEnHuisNietActief", ex);
            }
        }





        //ReservatiesZoekenWindow
        public List<ReservatiesOpKlantInfo> ZoekReservatiesVolgensKlantId(int klantID)
        {
            try
            {
                return _parkenRepository.LeesReservatiesVolgensKlantId(klantID);
            }
            catch (Exception ex)
            {
                throw new ManagerException("ZoekReservatiesVolgensKlantId", ex);
            }
        }        
        public List<ReservatiesOpParkEnPeriodeInfo> ZoekReservatiesVolgensParkEnPeriod(int parkID, DateTime startDatum, DateTime eindDatum)
        {
            try
            {
                return _parkenRepository.LeesReservatiesOpParkEnPeriod(parkID, startDatum, eindDatum);
            }
            catch (Exception ex)
            {
                throw new ManagerException("ZoekReservatiesVolgensParkEnPeriod", ex);
            }
        }
       
      
        
        
       
       
    }
}
