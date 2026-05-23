using Bibliotheksverwaltung.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace BibliotheksverwaltungInterface.Contracts
{
    [ServiceContract]
    public interface IBibliotheksWCFService
    {
    
        [OperationContract]
        string SpeichereNeuesBuch(BuchDTO neuesBuch);

        [OperationContract]
        ICollection<BuchDTO> LadeAlleBuecher();

        [OperationContract]
        BuchDTO LadeBuchMittels(int id);

        [OperationContract]

        ICollection<AusleiherDTO> LadeAlleAusleiher();
    }
}
