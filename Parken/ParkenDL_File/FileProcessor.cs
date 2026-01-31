using ParkenBL.Exceptions;
using ParkenBL.Interfaces;
using ParkenBL.Model;

namespace ParkenDL_File
{
    public class FileProcessor : IFileProcessor
    {
        public (List<Park>, List<Klant>) LeesFiles(string faciliteitenFilePath, string huis_reservatiesFilePath, string huizenFilePath, string klanten_parkFilePath, string park_huizenFilePath, string parkenFilePath, string parken_faciliteitenFilePath, string reservatiesFilePath)
        {
            //faciliteiten
            //(id en beschrijving).
            Dictionary<int,Faciliteit> faciliteitenDic = new ();
            try
            {
                using (StreamReader sr = new StreamReader(faciliteitenFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split(',');

                        if (!faciliteitenDic.ContainsKey(int.Parse(lijnen[0])))
                        {
                            faciliteitenDic.Add(int.Parse(lijnen[0]), new Faciliteit(int.Parse(lijnen[0]), lijnen[1]));
                        }
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - faciliteitenFilePath", ex); }

            //parken_faciliteiten
            //(park_id en faciliteit_id).
            Dictionary<int, List<Faciliteit>> parkFaciliteitDic = new();
            try
            {
                using (StreamReader sr = new StreamReader(parken_faciliteitenFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split(',');

                        if(!parkFaciliteitDic.ContainsKey(int.Parse(lijnen[0])) && faciliteitenDic.ContainsKey(int.Parse(lijnen[1])))
                        {
                            parkFaciliteitDic.Add(int.Parse(lijnen[0]), new List<Faciliteit>());
                        }
                        if (parkFaciliteitDic.ContainsKey(int.Parse(lijnen[0])) && faciliteitenDic.ContainsKey(int.Parse(lijnen[1])))
                        {
                            parkFaciliteitDic[int.Parse(lijnen[0])].Add(faciliteitenDic[int.Parse(lijnen[1])]);
                        }
                        
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - parken_faciliteitenFilePath", ex); }

            //Parken
            //(id, naam en locatie).
            Dictionary<int, Park> parkenDIC = new();
            try
            {
                using (StreamReader sr = new StreamReader(parkenFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split(',');

                        if (!parkenDIC.ContainsKey(int.Parse(lijnen[0])))
                        {
                            parkenDIC.Add(int.Parse(lijnen[0]), new Park(int.Parse(lijnen[0]), lijnen[1], lijnen[2], parkFaciliteitDic[int.Parse(lijnen[0])]));
                        }
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - parkenFilePath", ex); }

            //park_huizen
            //(park_id en huis_id).
            Dictionary<int, Park> HuisParkDIC = new(); //كل بيت لازم يكون بيه بارك
            Dictionary<int, List<int>> parkHuizenDIC = new(); //حتى نملى لستة البيوت الموجوده بالبارك

            try
            {
                using (StreamReader sr = new StreamReader(park_huizenFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split(',');

                        HuisParkDIC.Add(int.Parse(lijnen[1]), parkenDIC[int.Parse(lijnen[0])]); // الهدف منه هو عندما ننشء منزل لازم يحتوي على كائن بارك

                        if (!parkHuizenDIC.ContainsKey(int.Parse(lijnen[0])))
                        {
                            parkHuizenDIC.Add(int.Parse(lijnen[0]), new List<int>());
                        }
                        parkHuizenDIC[int.Parse(lijnen[0])].Add(int.Parse(lijnen[1]));
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - park_huizenFilePath", ex); }



            //Huis
            //(id, straat, nummer, isActief en het aantal personen).
            Dictionary<int, Huis> huizenDIC = new();
            try
            {
                using (StreamReader sr = new StreamReader(huizenFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split(',');

                        if (!huizenDIC.ContainsKey(int.Parse(lijnen[0])))
                        {
                            huizenDIC.Add(int.Parse(lijnen[0]), new Huis(int.Parse(lijnen[0]), lijnen[1], lijnen[2], bool.Parse(lijnen[3]), int.Parse(lijnen[4]), HuisParkDIC[int.Parse(lijnen[0])]));
                        }
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - huizenFilePath", ex); }

            //List van huizen in park
            foreach(var parkIdsENZijnListVanHuizen in parkHuizenDIC)
            {
                foreach(var huizenListInPark in parkIdsENZijnListVanHuizen.Value)
                {
                    parkenDIC[parkIdsENZijnListVanHuizen.Key].Huizen.Add(huizenDIC[huizenListInPark]);
                }
            }

            //Klanten
            //(klant_id, naam en adres).
            Dictionary<int, Klant> klantenDic = new Dictionary<int, Klant>();
            try
            {
                using (StreamReader sr = new StreamReader(klanten_parkFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split('|');

                        if (!klantenDic.ContainsKey(int.Parse(lijnen[0])))
                        {
                            klantenDic.Add(int.Parse(lijnen[0]), new Klant(int.Parse(lijnen[0]), lijnen[1], lijnen[2]));
                        }
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - klanten_parkFile", ex); }

            //Reservaties
            //(reservatie_id, startdatum, einddatum en klant_nummer).
            Dictionary<int,Reservatie> reservatiesDic = new();
            try
            {
                using (StreamReader sr = new StreamReader(reservatiesFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split(',');
                        if (!reservatiesDic.ContainsKey(int.Parse(lijnen[0])))
                        {
                            reservatiesDic.Add(int.Parse(lijnen[0]), new Reservatie(int.Parse(lijnen[0]), DateTime.Parse(lijnen[1]), DateTime.Parse(lijnen[2]), klantenDic[int.Parse(lijnen[3])]));
                        }
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - reservatiesFilePath", ex); }

            //huis_reservaties
            //(huis_id en reservatie_id)
            try
            {
                using (StreamReader sr = new StreamReader(huis_reservatiesFilePath))
                {
                    string lijn;
                    while ((lijn = sr.ReadLine()) != null)
                    {
                        var lijnen = lijn.Split(',');
                        if (huizenDIC.ContainsKey(int.Parse(lijnen[0])) && reservatiesDic.ContainsKey(int.Parse(lijnen[1])))
                        {
                            huizenDIC[int.Parse(lijnen[0])].Reservaties.Add(reservatiesDic[int.Parse(lijnen[1])]);
                        }
                    }
                }
            }
            catch (Exception ex) { throw new DomeinException($"LeesFiles - huis_reservatiesFilePath", ex); }



            //GeaffecteerdeReservaties
            List<Park> parken = parkenDIC.Values.ToList();
            foreach (Park park in parken)
            {
                foreach (Huis huis in park.Huizen)
                {
                    if (!huis.IsActief && huis.Reservaties != null && huis.Reservaties.Count > 0)
                    {
                        foreach (Reservatie reservatie in huis.Reservaties)
                        {
                            if (reservatie.EindDatum.Date >= DateTime.Today)
                            {
                                reservatie.IsGeaffecteerd = true;
                            }
                        }
                    }
                }
            }
            return (parken, klantenDic.Values.ToList());
        }
    }
}