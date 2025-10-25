

using Microsoft.AspNetCore.Http;
using System.Xml.Linq;

namespace DesafioTecnicoUnecont.Domain.Interface.Service
{
    public interface IArquivoService
    {
        Task<TEntity> DeserializeXml<TEntity>(IFormFile file);
    }
}
