using DesafioTecnicoUnecont.Domain.Entity;
using DesafioTecnicoUnecont.Domain.Interface.Repository.Base;
using DesafioTecnicoUnecont.Domain.Interface.Service;
using DesafioTecnicoUnecont.Domain.Service.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DesafioTecnicoUnecont.Domain.Service
{
    public class NotaFiscalService : ServiceBase<NotaFiscal>, INotaFiscalService
    {
        public NotaFiscalService(IRepositoryBase<NotaFiscal> repository) 
            : base(repository)
        {
        }
    }
}
