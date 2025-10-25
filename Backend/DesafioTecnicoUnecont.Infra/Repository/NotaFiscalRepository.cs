using DesafioTecnicoUnecont.Domain.Entity;
using DesafioTecnicoUnecont.Domain.Interface.Repository;
using DesafioTecnicoUnecont.Infra.Context;
using DesafioTecnicoUnecont.Infra.Repository.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Infra.Repository
{
    public class NotaFiscalRepository : RepositoryBase<NotaFiscal>, INotaFiscalRepository
    {
        public NotaFiscalRepository(AppDbContext context) 
            : base(context)
        {
        }
        public override async Task DeleteAsync(int id)
        {
            var nota = await _dbSet
                        .Include(n => n.Prestador)
                        .Include(n => n.Tomador)
                        .Include(n => n.Servico)
                        .FirstOrDefaultAsync(n => n.Id == id);
            if (nota == null)
                throw new KeyNotFoundException("Não foi possível encontrar a nota fiscal.");
            _dbSet.Remove(nota);
            await _context.SaveChangesAsync();
        }
    }
}
