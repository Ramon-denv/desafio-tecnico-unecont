using DesafioTecnicoUnecont.Domain.Entity;
using DesafioTecnicoUnecont.Domain.Interface.Service;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace DesafioTecnicoUnecont.Domain.Service
{
    public class ArquivoXmlService : IArquivoService  
    {

        public async Task<TEntity> DeserializeXml<TEntity>(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("O arquivo XML é inválido ou está vazio.", nameof(file));

            try
            {
                await using (var stream = file.OpenReadStream())
                {
                    var serializer = new XmlSerializer(typeof(TEntity));

                    if (serializer.Deserialize(stream) is not TEntity dados)
                        throw new InvalidOperationException($"Não foi possível desserializar o XML em {typeof(TEntity).Name}.");

                    return dados;
                }                
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
