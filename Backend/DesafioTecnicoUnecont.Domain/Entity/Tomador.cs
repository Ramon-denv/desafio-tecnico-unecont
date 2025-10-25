using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Domain.Entity
{
    public class Tomador : Pessoa
    {
        public Tomador()
        {
            NotasFiscais = new List<NotaFiscal>();
        }
        public Tomador(string cnpj)
            : base(cnpj)
        {
            NotasFiscais = new List<NotaFiscal>();
        }
        public Tomador(string cnpj, ICollection<NotaFiscal> notaFiscal)
            : base(cnpj)
        {
            NotasFiscais = notaFiscal;
        }
        public ICollection<NotaFiscal> NotasFiscais { get; set; }
    }
}
