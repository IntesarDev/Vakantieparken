using Microsoft.Data.SqlClient;
using System.Data;
using ParkenBL.Interfaces;
using ParkenBL.Exceptions;
using ParkenBL.DTOs;
using ParkenBL.Model;


namespace ParkenDL_SQL
{
    public class ParkenRepository : IParkenRepository
    {
        private string _connectionString;
        public ParkenRepository(string connectionString)
        {
            _connectionString = connectionString;
        }



        public void SchrijfAlleBestandenInDataBank((List<Park> parken, List<Klant> klanten) dataVanFiles)
        {
            List<int> heeftParken = new List<int>();
            List<int> heefKlanten = new List<int>();
            List<int> heefHuizen = new List<int>();
            List<int> heefFaciliteiten = new List<int>();
            List<int> heefReservaties = new List<int>();
            HashSet<(int, int)> heefParkFaciliteiten = new HashSet<(int, int)>();

            //heeft
            string sqlParkID = "SELECT id FROM Park";
            string sqlKlantID = "SELECT id FROM Klant";
            string sqlHuisID = "SELECT id FROM Huis";
            string sqlReservatieID = "SELECT id FROM Reservatie";
            string sqlFaciliteitID = "SELECT id FROM Faciliteit";
            string sqlParkFaciliteit = "SELECT park_id, faciliteit_id FROM Park_Faciliteit";



            //schrijf
            string sqlPark = "INSERT INTO Park(id, naam, locatie) VALUES (@id, @naam, @locatie);";
            string sqlKlant = "INSERT INTO Klant(id, naam, adres) VALUES (@id, @naam, @adres);";
            string sqlHuis = "INSERT INTO Huis(id, straatNaam, nr, isActief, capaciteit, park_id) VALUES (@id, @straat, @nummer, @isActief, @capaciteit, @park_id);";
            string sqlIdentetyInsertOn = "SET IDENTITY_INSERT Reservatie ON;";
            string sqlReservatie = "INSERT INTO Reservatie(id ,klant_id, start_reservatie, end_reservatie, isGeafcteerd, huis_id) VALUES (@id, @klant_id, @startDatum, @eindDatum, @isGeaffecteerd, @huis_id);";
            string sqlIdentetyInsertOff = "SET IDENTITY_INSERT Reservatie OFF;";
            string sqlFaciliteit = "INSERT INTO Faciliteit(id, beschrijving) VALUES (@id, @beschrijving);";
            string sqlPark_Faciliteit = "INSERT INTO Park_Faciliteit(park_id, faciliteit_id) VALUES (@park_id, @faciliteit_id);";



            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.Transaction = conn.BeginTransaction();
                    
                    //heeft beginen
                    cmd.CommandText = sqlParkID;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            heeftParken.Add((int)reader["id"]);
                        }
                    }

                    cmd.CommandText = sqlKlantID;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            heefKlanten.Add((int)reader["id"]);
                        }
                    }

                    cmd.CommandText = sqlHuisID;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            heefHuizen.Add((int)reader["id"]);
                        }
                    }

                    cmd.CommandText = sqlFaciliteitID;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            heefFaciliteiten.Add((int)reader["id"]);
                        }
                    }

                    cmd.CommandText = sqlParkFaciliteit;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            heefParkFaciliteiten.Add(((int)reader["park_id"], (int)reader["faciliteit_id"]));
                        }
                    }
                    cmd.CommandText = sqlReservatieID;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            heefReservaties.Add((int)reader["id"]);
                        }
                    }



                    // Insert Faciliteiten
                    cmd.CommandText = sqlFaciliteit;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@beschrijving", SqlDbType.NVarChar));
                    foreach (Park park in dataVanFiles.parken)
                    {
                        foreach (Faciliteit faciliteit in park.Faciliteiten)
                        {
                            if (!heefFaciliteiten.Contains(faciliteit.Id))
                            {
                                cmd.Parameters["@id"].Value = faciliteit.Id;
                                cmd.Parameters["@beschrijving"].Value = faciliteit.Beschrijving;
                                cmd.ExecuteNonQuery();
                                heefFaciliteiten.Add(faciliteit.Id);   // ضفت الفاسلتيت للقائمة حتى المكرر خاف عدنا فاسلتيت مكرره متنكتب الداتا                            
                            }
                        }
                    }

                    // Insert Parken
                    cmd.CommandText = sqlPark;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@naam", SqlDbType.NVarChar));
                    cmd.Parameters.Add(new SqlParameter("@locatie", SqlDbType.NVarChar));
                    foreach (Park park in dataVanFiles.parken)
                    {
                        if (!heeftParken.Contains(park.Id))
                        {
                            cmd.Parameters["@id"].Value = park.Id;
                            cmd.Parameters["@naam"].Value = park.Naam;
                            cmd.Parameters["@locatie"].Value = park.Locatie;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    // Insert Park_Faciliteit
                    cmd.CommandText = sqlPark_Faciliteit;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new SqlParameter("@park_id", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@faciliteit_id", SqlDbType.Int));
                    foreach (Park park in dataVanFiles.parken)
                    {
                        foreach (Faciliteit faciliteit in park.Faciliteiten)
                        {
                            var key = (park.Id, faciliteit.Id);
                            if (!heefParkFaciliteiten.Contains(key))
                            {
                                cmd.Parameters["@park_id"].Value = park.Id;
                                cmd.Parameters["@faciliteit_id"].Value = faciliteit.Id;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Insert Klanten
                    cmd.CommandText = sqlKlant;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@naam", SqlDbType.NVarChar));
                    cmd.Parameters.Add(new SqlParameter("@adres", SqlDbType.NVarChar));
                    foreach (Klant klant in dataVanFiles.klanten)
                    {
                        if (!heefKlanten.Contains(klant.Id))
                        {
                            cmd.Parameters["@id"].Value = klant.Id;
                            cmd.Parameters["@naam"].Value = klant.Naam;
                            cmd.Parameters["@adres"].Value = klant.Adres;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Insert Huizen
                    cmd.CommandText = sqlHuis;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@straat", SqlDbType.NVarChar));
                    cmd.Parameters.Add(new SqlParameter("@nummer", SqlDbType.NVarChar));
                    cmd.Parameters.Add(new SqlParameter("@isActief", SqlDbType.Bit));
                    cmd.Parameters.Add(new SqlParameter("@capaciteit", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@park_id", SqlDbType.Int));
                    foreach (Park park in dataVanFiles.parken)
                    {
                        foreach (Huis huis in park.Huizen)
                        {
                            if (!heefHuizen.Contains(huis.Id))
                            {
                                cmd.Parameters["@id"].Value = huis.Id;
                                cmd.Parameters["@straat"].Value = huis.Straat;
                                cmd.Parameters["@nummer"].Value = huis.HuisNr;
                                cmd.Parameters["@isActief"].Value = huis.IsActief;
                                cmd.Parameters["@capaciteit"].Value = huis.Capaciteit;
                                cmd.Parameters["@park_id"].Value = park.Id;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // enable Identity Insert
                    cmd.CommandText = sqlIdentetyInsertOn;
                    cmd.Parameters.Clear();
                    cmd.ExecuteNonQuery();


                    // Insert Reservaties
                    cmd.CommandText = sqlReservatie;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@klant_id", SqlDbType.Int));
                    cmd.Parameters.Add(new SqlParameter("@startDatum", SqlDbType.Date));
                    cmd.Parameters.Add(new SqlParameter("@eindDatum", SqlDbType.Date));
                    cmd.Parameters.Add(new SqlParameter("@isGeaffecteerd", SqlDbType.Bit));
                    cmd.Parameters.Add(new SqlParameter("@huis_id", SqlDbType.Int));
                    foreach (Park park in dataVanFiles.parken)
                    {
                        foreach (Huis huis in park.Huizen)
                        {
                            if (huis.Reservaties != null && huis.Reservaties.Count > 0)
                            {
                                foreach (Reservatie reservatie in huis.Reservaties)
                                {
                                    if (!heefReservaties.Contains(reservatie.Id))
                                    {
                                        cmd.Parameters["@id"].Value = reservatie.Id;
                                        cmd.Parameters["@klant_id"].Value = reservatie.Klant.Id;
                                        cmd.Parameters["@startDatum"].Value = reservatie.StartDatum;
                                        cmd.Parameters["@eindDatum"].Value = reservatie.EindDatum;
                                        cmd.Parameters["@isGeaffecteerd"].Value = reservatie.IsGeaffecteerd;
                                        cmd.Parameters["@huis_id"].Value = huis.Id;
                                        cmd.ExecuteNonQuery();
                                        //heeftReservaties.Add(reservatie.ID.Value);
                                    }
                                }
                            }
                        }
                    }

                    // disable Identity Insert
                    cmd.CommandText = sqlIdentetyInsertOff;
                    cmd.Parameters.Clear();
                    cmd.ExecuteNonQuery();


                    cmd.Transaction.Commit();
                }
                catch (Exception ex)
                {
                    cmd.Transaction.Rollback();
                    throw new DomeinException("SchrijfAlleBestandenInDataBank", ex);
                }
            }
        }









        //gefcteerdeReservaties
        public List<GeaffecteerdeReservatieInfo> LeesGeffecteerdReservatis()
        {
            List<GeaffecteerdeReservatieInfo> reservatis = new List<GeaffecteerdeReservatieInfo>();

            string sql = @"SELECT r.id AS ReservatieID, r.start_reservatie, r.end_reservatie, 
                                  k.naam AS KlantNaam, k.adres AS KlantAdres,
                                  p.naam AS ParkNaam, p.locatie AS ParkLocatie,
                                  h.straatNaam AS HuisAdres, h.nr AS HuisNummer                                                             
                            FROM  Reservatie r        
                            JOIN Klant k ON r.klant_id = k.id     
                            JOIN Huis h ON r.huis_id = h.id      
                            JOIN Park p ON h.park_id = p.id       
                            WHERE r.isGeafcteerd = 1
                            ORDER BY end_reservatie";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reservatis.Add(new GeaffecteerdeReservatieInfo((int)reader["ReservatieID"], (DateTime)reader["start_reservatie"], (DateTime)reader["end_reservatie"],
                                                                         (string)reader["KlantNaam"], (string)reader["KlantAdres"], (string)reader["ParkNaam"], (string)reader["ParkLocatie"],
                                                                         (string)reader["HuisAdres"], (string)reader["HuisNummer"]));
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesGeffecteerdReservatis", ex);
                }
            }
            return reservatis;
        }









        //gezamlijk 1_2 MaakNieuweReservatie
        public bool HeeftKlant(string klantNaam)
        {
            string sql = "SELECT COUNT(*) FROM Klant WHERE LOWER(naam) = LOWER(@naam)";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@naam", SqlDbType.NVarChar));
                    cmd.Parameters["@naam"].Value = klantNaam;
                    int n = (int)cmd.ExecuteScalar();
                    if (n > 0) return true; else return false;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("HeeftKlant", ex);
                }
            }
        }
        public List<Klant> LeesKlantenVolgensNaam(string klantName)
        {
            List<Klant> klanten = new List<Klant>();

            string sql = "SELECT * FROM Klant WHERE LOWER(naam) = LOWER(@naam)";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@naam", SqlDbType.NVarChar));
                    cmd.Parameters["@naam"].Value = klantName;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            klanten.Add(new Klant((int)reader["id"], (string)reader["naam"], (string)reader["adres"]));
                        }
                    }
                    return klanten;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesKlantenVolgensNaam", ex);
                }
            }
        }
        public List<int> LeesDeMaxVanCapaciteitenOpParkId(int parkId)
        {
            int maxCapacitiet = 0;

            List<int> capaciteiten = new List<int>();

            string sql = @"SELECT MAX(h.capaciteit) AS MaxCapacity FROM Huis h WHERE h.park_id = @parkID";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@parkID", SqlDbType.Int));
                    cmd.Parameters["@parkID"].Value = parkId;

                    var resultaat = cmd.ExecuteScalar();

                    if (resultaat != null && resultaat != DBNull.Value)
                    {
                        maxCapacitiet = (int)resultaat;
                    }

                    for (int i = 1; i <= maxCapacitiet; i++)
                    {
                        capaciteiten.Add(i);
                    }

                    return capaciteiten;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesDeMaxVanCapaciteitenOpParkId", ex);
                }
            }
        }
        public List<HuisInfo> LeesAlleBeschikbareHuizen(int parkId, int aantalPersonen, DateTime startDatum, DateTime eindDatum)
        {
            List<HuisInfo> beschikbarHuisen = new List<HuisInfo>();

            string sql = @" SELECT h.*  FROM Huis h WHERE h.park_id = @parkId AND h.capaciteit >= @aantalPersonen AND h.isActief = 1                         
                            AND NOT EXISTS (SELECT 1 FROM Reservatie r WHERE r.huis_id = h.id AND r.start_reservatie <= @eindDatum AND r.end_reservatie >= @startDatum)                      
                            ORDER BY h.capaciteit ,h.straatNaam, h.nr;";


            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;

                    cmd.Parameters.Add(new SqlParameter("@parkId", SqlDbType.Int));
                    cmd.Parameters["@parkId"].Value = parkId;
                    cmd.Parameters.Add(new SqlParameter("@aantalPersonen", SqlDbType.Int));
                    cmd.Parameters["@aantalPersonen"].Value = aantalPersonen;
                    cmd.Parameters.Add(new SqlParameter("@startDatum", SqlDbType.Date));
                    cmd.Parameters["@startDatum"].Value = startDatum;
                    cmd.Parameters.Add(new SqlParameter("@eindDatum", SqlDbType.Date));
                    cmd.Parameters["@eindDatum"].Value = eindDatum;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            beschikbarHuisen.Add(new HuisInfo((int)reader["id"], (string)reader["straatNaam"], (string)reader["nr"], (bool)reader["isActief"], (int)reader["capaciteit"]));
                        }
                    }
                    return beschikbarHuisen;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesAlleBeschikbareHuizen", ex);
                }
            }
        }
        public void SchrijfNieuweReservatie(int klantId, DateTime startDatum, DateTime eindDatum, int huisId)
        {
            string insertReservatieSql = @"INSERT INTO Reservatie (klant_id, start_reservatie, end_reservatie, huis_id, isGeafcteerd)
                                            VALUES (@klantId, @startDatum, @eindDatum, @huisId, 0);";


            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = insertReservatieSql;
                    cmd.Parameters.Add(new SqlParameter("@klantId", SqlDbType.Int));
                    cmd.Parameters["@klantId"].Value = klantId;
                    cmd.Parameters.Add(new SqlParameter("@startDatum", SqlDbType.Date));
                    cmd.Parameters["@startDatum"].Value = startDatum;
                    cmd.Parameters.Add(new SqlParameter("@eindDatum", SqlDbType.Date));
                    cmd.Parameters["@eindDatum"].Value = eindDatum;
                    cmd.Parameters.Add(new SqlParameter("@huisId", SqlDbType.Int));
                    cmd.Parameters["@huisId"].Value = huisId;
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new DomeinException("SchrijfNieuweReservatie", ex);
                }
            }
        }
        

        //tabItem1 MaakNieuweReservatie
        public List<ParkInfo> LeesParken()
        {
            var parkenList = new List<ParkInfo>();
            string sql = "SELECT * FROM Park";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    IDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        parkenList.Add(new ParkInfo((int)reader["id"], (string)reader["naam"], (string)reader["locatie"]));
                    }
                    return parkenList;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesParken", ex);
                }
            }
        }
      

        //tabItem2 MaakNieuweReservatie
        public List<Faciliteit> LeesAlleFaciliteiten()
        {
            List<Faciliteit> faciliteiten = new List<Faciliteit>();

            string sql = "SELECT * FROM Faciliteit ORDER BY beschrijving";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            faciliteiten.Add(new Faciliteit((int)reader["id"], (string)reader["beschrijving"]));
                        }
                    }
                    return faciliteiten;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesAlleFaciliteiten", ex);
                }
            }
        }
        public List<ParkInfo> LeesParksVolgensFaciliteiten(List<Faciliteit> faciliteiten)
        {
            string faciliteitenStringIds = "";

            List<ParkInfo> parken = new List<ParkInfo>();

            for (int i = 0; i < faciliteiten.Count; i++)
            {
                faciliteitenStringIds += $"@pf{i},";
            }
            faciliteitenStringIds = faciliteitenStringIds.Remove(faciliteitenStringIds.Length - 1);


            string sql = $@"SELECT p.id, p.naam, p.locatie
                            FROM Park p
                            INNER JOIN Park_Faciliteit pf ON p.id = pf.park_id
                            WHERE pf.faciliteit_id IN ({faciliteitenStringIds})
                            GROUP BY p.id, p.naam, p.locatie
                            HAVING COUNT(DISTINCT pf.faciliteit_id) = @aantalFaciliteiten";



            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;

                    cmd.Parameters.Add(new SqlParameter("@aantalFaciliteiten", SqlDbType.Int));
                    cmd.Parameters["@aantalFaciliteiten"].Value = faciliteiten.Count;

                    for (int i = 0; i < faciliteiten.Count; i++)
                    {
                        cmd.Parameters.AddWithValue($"@pf{i}", faciliteiten[i].Id);
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            parken.Add(new ParkInfo((int)reader["id"], (string)reader["naam"], (string)reader["locatie"]));
                        }
                    }
                    return parken;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesParksVolgensFaciliteiten", ex);
                }
            }
        }











        //HuizenInOnderhoudZettenWindow 
        public List<HuisInfo> LeesActieveHuizenVolgensParkId(int parkId)
        {
            var huisen = new List<HuisInfo>();

            string sql = "SELECT * FROM Huis WHERE park_id = @parkId AND isActief = 1 ORDER BY straatNaam, nr";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@parkId", parkId);

                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            huisen.Add(new HuisInfo((int)reader["id"], (string)reader["straatNaam"], (string)reader["nr"], (bool)reader["isActief"], (int)reader["capaciteit"]));
                        }
                    }

                    return huisen;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesActieveHuizenVolgensParkId", ex);
                }
            }
        }
        public List<Reservatie> LeesReservatiesVolgensHuisId(int huisId)
        {
            var reservatis = new List<Reservatie>();

            string sql = @" SELECT r.id AS ReservatieID, r.start_reservatie, r.end_reservatie, 
                                   k.id AS KlantID, k.naam AS KlantNaam, k.adres AS KlantAdres                               
                            FROM Reservatie r  
                            JOIN Klant k ON r.klant_id = k.id     
                            WHERE 
                                r.huis_id = @huis_id AND 
                                r.end_reservatie >= @vandaag
                            ORDER BY 
                                r.end_reservatie, KlantNaam";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@huis_id", huisId);
                    cmd.Parameters.AddWithValue("@vandaag", DateTime.Today);

                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reservatis.Add(new Reservatie((int)reader["ReservatieID"], (DateTime)reader["start_reservatie"], (DateTime)reader["end_reservatie"],
                                                          new Klant((int)reader["KlantID"], (string)reader["KlantNaam"], (string)reader["KlantAdres"])));
                        }
                    }
                    return reservatis;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesReservatiesVolgensHuisId", ex);
                }
            }
        }
        public void MaakReservaiesGeffecteerdEnMaakHuisNietActief(int huisId, List<Reservatie> reservatis)
        {
            string huisQuery = "UPDATE Huis SET isActief = 0 WHERE id = @huisID";
            string updateGeffectedkalnten = "UPDATE Reservatie SET isGeafcteerd = 1 WHERE id = @reservatieID";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.Transaction = conn.BeginTransaction();

                    cmd.CommandText = huisQuery;
                    cmd.Parameters.Add(new SqlParameter("@huisID", SqlDbType.Int)).Value = huisId;
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = updateGeffectedkalnten;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new SqlParameter("@reservatieID", SqlDbType.Int));

                    foreach (var reservatie in reservatis)
                    {
                        cmd.Parameters["@reservatieID"].Value = reservatie.Id;
                        cmd.ExecuteNonQuery();
                    }
                    cmd.Transaction.Commit();
                }
                catch (Exception ex)
                {
                    cmd.Transaction.Rollback();
                    throw new DomeinException("MaakReservaiesGeffecteerdEnMaakHuisNietActief", ex);
                }
            }
        }





        //ReservatiesZoekenWindow
        public List<ReservatiesOpKlantInfo> LeesReservatiesVolgensKlantId(int klantId)
        {
            List<ReservatiesOpKlantInfo> reservatisOpKlanten = new List<ReservatiesOpKlantInfo>();

            string sql = @"SELECT r.id AS 'Reservatie id', r.start_reservatie AS 'Start datum', r.end_reservatie AS 'Eind datum',
                                  p.naam AS 'Park naam', p.locatie AS 'Park locatie',
                                  h.id AS 'Huis id',
                                  CONCAT(h.straatNaam, ' ', h.nr) AS 'Huis adres',
                                  h.capaciteit AS 'capaciteit van huis'
                                 FROM Reservatie r                              
                                 INNER JOIN Huis h ON r.huis_id = h.id                               
                                 INNER JOIN Park p ON h.park_id = p.id                                
                                 WHERE r.klant_id = @klantID                      
                                 ORDER BY r.start_reservatie ASC, p.locatie ASC;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;

                    cmd.Parameters.Add(new SqlParameter("@klantID", SqlDbType.Int));
                    cmd.Parameters["@klantID"].Value = klantId;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reservatisOpKlanten.Add(new ReservatiesOpKlantInfo
                            (
                                (int)reader["Reservatie id"], Convert.ToDateTime(reader["Start datum"]).ToString("dd/MM/yyyy"), Convert.ToDateTime(reader["Eind datum"]).ToString("dd/MM/yyyy"),
                                (string)reader["Park naam"], (string)reader["Park locatie"], (int)reader["Huis id"], (int)reader["capaciteit van huis"], (string)reader["Huis adres"]));
                        }
                    }
                    return reservatisOpKlanten;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesReservatiesVolgensKlantId", ex);
                }
            }
        }     
        public List<ReservatiesOpParkEnPeriodeInfo> LeesReservatiesOpParkEnPeriod(int parkId, DateTime startDatum, DateTime eindeDatum)
        {
            string sql = @" SELECT r.id AS 'Reservatie id', r.start_reservatie AS 'Start datum', r.end_reservatie AS 'Eind datum',
                                   k.id AS 'Klant id', k.naam AS 'Klant naam',
                                   h.id AS 'Huis id',
                                   CONCAT(h.straatNaam, ' ', h.nr) AS 'Huis Adres',
                                   h.capaciteit AS 'capaciteit van huis'
                            FROM Reservatie r                            
                            INNER JOIN Huis h ON r.huis_id = h.id                        
                            INNER JOIN Park p ON h.park_id = p.id               
                            INNER JOIN Klant k ON r.klant_id = k.id    
                            WHERE 
                                p.id = @parkID AND 
                                r.start_reservatie >= @startDatum AND 
                                r.end_reservatie <= @eindDatum
                            ORDER BY 
                                r.start_reservatie, k.id;";

            List<ReservatiesOpParkEnPeriodeInfo> reservatiesOpParkEnPerieode = new List<ReservatiesOpParkEnPeriodeInfo>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@parkID", SqlDbType.Int) { Value = parkId });
                    cmd.Parameters.Add(new SqlParameter("@startDatum", SqlDbType.Date) { Value = startDatum });
                    cmd.Parameters.Add(new SqlParameter("@eindDatum", SqlDbType.Date) { Value = eindeDatum });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reservatiesOpParkEnPerieode.Add(new ReservatiesOpParkEnPeriodeInfo((int)reader["Reservatie id"], Convert.ToDateTime(reader["Start datum"]).ToString("dd/MM/yyyy"), Convert.ToDateTime(reader["Eind datum"]).ToString("dd/MM/yyyy"),
                                                                                       (int)reader["Klant id"], (string)reader["Klant naam"], (int)reader["Huis id"], (string)reader["Huis Adres"], (int)reader["capaciteit van huis"]));

                        }
                    }
                    return reservatiesOpParkEnPerieode;
                }
                catch (Exception ex)
                {
                    throw new DomeinException("LeesReservatiesOpParkEnPeriod", ex);
                }
            }
        }


        



       
      
       
      
    }
}