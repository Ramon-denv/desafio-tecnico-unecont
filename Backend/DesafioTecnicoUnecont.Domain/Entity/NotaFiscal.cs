using DesafioTecnicoUnecont.Domain.Entity.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Domain.Entity
{
    public class NotaFiscal : EntityBase
    {
        public NotaFiscal() { 
            Prestador = new Prestador();
            Tomador = new Tomador();
            Servico = new Servico();
        }
        public NotaFiscal(string numNota, DateTime dataEmissao, Prestador prestador, Tomador tomador, Servico servico)
        {
            NumNota = numNota;
            DataEmissao = dataEmissao;
            Prestador = prestador;
            Tomador = tomador;
            Servico = servico;
        }

        public string NumNota { get; set; }
        public DateTime DataEmissao { get; set; }
        public Prestador Prestador { get; set; }
        public Tomador Tomador { get; set; }
        public Servico Servico { get; set; }
    }
}
