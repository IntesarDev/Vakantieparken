using ParkenBL.Exceptions;
using ParkenBL.Interfaces;

namespace ParkenBL.Managers
{
    public class BestandenDataUploadManager
    {
        private IFileProcessor _fileProcessor;
        private IParkenRepository _parkenRepository;

        public BestandenDataUploadManager(IFileProcessor fileProcessor, IParkenRepository parkenRepository)
        {
            _fileProcessor = fileProcessor;
            _parkenRepository = parkenRepository;
        }
        public void UploadFilesNaarDB(string faciliteitenFilePath, string huis_reservatiesFilePath, string huizenFilePath, string klanten_parkFilePath, string park_huizenFilePath, string parkenFilePath, string parken_faciliteitenFilePath, string reservatiesFilePath)
        {
            try
            {
                var tuple = _fileProcessor.LeesFiles(faciliteitenFilePath, huis_reservatiesFilePath, huizenFilePath, klanten_parkFilePath, park_huizenFilePath, parkenFilePath, parken_faciliteitenFilePath, reservatiesFilePath);
                _parkenRepository.SchrijfAlleBestandenInDataBank(tuple);
            }
            catch (Exception ex)
            {
                throw new ManagerException("UploadFilesNaarDB", ex);
            }
        }
    }
}
