using DesafioTecnicoUnecont.Domain.Entity.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Domain.Entity
{
    public class Servico : EntityBase   
    {
        public Servico() 
        {
            NotasFiscais = new List<NotaFiscal>();
        }
        public Servico(string descricao, decimal valor) 
        {
            Descricao = descricao; 
            Valor = valor;
            NotasFiscais = new List<NotaFiscal>();
        }
        public Servico(string descricao, decimal valor, ICollection<NotaFiscal> notasFiscais) 
        {
            Descricao = descricao; 
            Valor = valor;
            NotasFiscais = notasFiscais;
        }
        public string? Descricao { get; set; }
        public decimal Valor { get; set; }

        public ICollection<NotaFiscal> NotasFiscais { get; set; }
    }
}
