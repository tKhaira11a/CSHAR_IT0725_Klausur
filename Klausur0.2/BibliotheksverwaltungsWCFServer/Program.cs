using BibliotheksverwaltungsWCFServer.Data;
using BibliotheksverwaltungsWCFServer.Entitys;
using BibliotheksverwaltungsWCFServer.WCFService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungsWCFServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ServiceHost bibHost = null;
            try
            {
                bibHost = new ServiceHost(typeof(BibliotheksWCFService));
                bibHost.Open();
                Console.WriteLine("Bibliothek-Service läuft...");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fehler: " + ex.Message);
            }
            finally
            {
                bibHost.Close();
            }
        }
    }
}
