
using DesafioTecnicoUnecont.Domain.Entity.Base;

namespace DesafioTecnicoUnecont.Domain.Entity
{
    public class Pessoa: EntityBase
    {
        public Pessoa() { }
        public Pessoa(string cnpj)
        {
            Cnpj = cnpj;
        }
        public string? Cnpj { get; set; }
    }
}
