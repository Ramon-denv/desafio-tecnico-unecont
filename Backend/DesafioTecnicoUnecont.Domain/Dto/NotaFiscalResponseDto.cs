using DesafioTecnicoUnecont.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Domain.Dto
{
    public class NotaFiscalResponseDto
    {
        public NotaFiscalResponseDto()
        { 
        }
        public NotaFiscalResponseDto(int id, string? numNota, DateTime dataEmissao, PrestadorResponseDto prestador, TomadorResponseDto tomador, ServicoResponseDto servico)
        {
            Id = id;
            NumNota = numNota;
            DataEmissao = dataEmissao;
            Prestador = prestador;
            Tomador = tomador;
            Servico = servico;
        }

        public int Id { get; set; }
        public string? NumNota { get; set; }
        public DateTime DataEmissao { get; set; }
        public PrestadorResponseDto Prestador { get; set; }
        public TomadorResponseDto Tomador { get; set; }
        public ServicoResponseDto Servico { get; set; }
    }
}
