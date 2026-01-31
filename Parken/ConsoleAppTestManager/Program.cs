using ParkenBL.Interfaces;
using ParkenBL.Managers;
using ParkenDL_File;
using ParkenDL_SQL;

namespace ConsoleAppTestManager
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string conn = @"Data Source=Gaith\SQLEXPRESS01;Initial Catalog=parkenDB;Integrated Security=True;Trust Server Certificate=True";


            string parkFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\parken.txt";
            string faciliteitFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\faciliteiten.txt";
            string klantFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\klanten_park.txt";
            string huisFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\huizen.txt";
            string reservatieFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\reservaties.txt";
            string Park_faciliteitFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\parken_faciliteiten.txt";
            string park_huisFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\park_huizen.txt";
            string huis_reservatieFile = @"C:\Users\Gaith Alsahaf\Desktop\HoGent\Graduaat\2de jaar\Sem 1\Gevorderd 1\Eindopdracht\Opgave\parkData\huis_reservaties.txt";


            IFileProcessor fileProcessor = new FileProcessor();
            IParkenRepository parkenRepository = new ParkenRepository(conn);     
            BestandenDataUploadManager bestandenDataUploadManager = new BestandenDataUploadManager(fileProcessor, parkenRepository);


            bestandenDataUploadManager.UploadFilesNaarDB(faciliteitFile, huis_reservatieFile, huisFile, klantFile, park_huisFile, parkFile, Park_faciliteitFile, reservatieFile);


            Console.WriteLine("Gedaan");
        }
    }
}
