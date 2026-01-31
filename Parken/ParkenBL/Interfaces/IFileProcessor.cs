using ParkenBL.Model;

namespace ParkenBL.Interfaces
{
    public interface IFileProcessor
    {
        (List<Park>, List<Klant>) LeesFiles(string faciliteitenFilePath, string huis_reservatiesFilePath, string huizenFilePath, string klanten_parkFilePath, string park_huizenFilePath, string parkenFilePath, string parken_faciliteitenFilePath, string reservatiesFilePath);
    }
}
