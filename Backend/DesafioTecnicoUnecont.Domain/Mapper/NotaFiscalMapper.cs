using DesafioTecnicoUnecont.Domain.Dto;
using DesafioTecnicoUnecont.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Domain.Mapper
{
    public static class NotaFiscalMapper
    {
        public static NotaFiscal ToEntity(this NotaFiscalXmlDto nota)
        {
            return new NotaFiscal
            {
                NumNota = nota.Numero,
                DataEmissao = nota.DataEmissao,
                Prestador = new Prestador(nota.Prestador.CNPJ),
                Tomador = new Tomador(nota.Tomador.CNPJ),
                Servico = new Servico(nota.Servico.Descricao, nota.Servico.Valor)
            };

        }
        public static NotaFiscalResponseDto ToDto(this NotaFiscal nota)
        {
            return new NotaFiscalResponseDto
            {
                Id = nota.Id,
                NumNota = nota.NumNota,
                DataEmissao = nota.DataEmissao,
                Prestador = new PrestadorResponseDto(nota.Prestador.Id, nota.Prestador.Cnpj),
                Tomador = new TomadorResponseDto(nota.Tomador.Id, nota.Tomador.Cnpj),
                Servico = new ServicoResponseDto(nota.Servico.Id, nota.Servico.Descricao, nota.Servico.Valor)
            };
        }

        public static IEnumerable<NotaFiscalResponseDto> ToDtoList(this IEnumerable<NotaFiscal> notas)
        {
            return notas.Select(nota => nota.ToDto());
        }

    }
}
