using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Domain.Entity
{
    public class Prestador: Pessoa
    {
        public Prestador() {
            NotasFiscais = new List<NotaFiscal>();
        }
        public Prestador(string cnpj)
            : base(cnpj)
        {
            NotasFiscais = new List<NotaFiscal>();
        }
        public Prestador(string cnpj, ICollection<NotaFiscal> notaFiscal)
            : base(cnpj)
        {
            NotasFiscais = notaFiscal;
        }
        public ICollection<NotaFiscal> NotasFiscais { get; set; }
    }
}
