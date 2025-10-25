using DesafioTecnicoUnecont.Domain.Interface.Repository;
using DesafioTecnicoUnecont.Domain.Interface.Repository.Base;
using DesafioTecnicoUnecont.Domain.Interface.Service;
using DesafioTecnicoUnecont.Domain.Interface.Service.Base;
using DesafioTecnicoUnecont.Domain.Service;
using DesafioTecnicoUnecont.Domain.Service.Base;
using DesafioTecnicoUnecont.Infra.Repository;
using DesafioTecnicoUnecont.Infra.Repository.Base;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Infra.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Base
            services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
            services.AddScoped(typeof(IServiceBase<>), typeof(ServiceBase<>));

            services.AddScoped<INotaFiscalService, NotaFiscalService>();
            services.AddScoped<INotaFiscalRepository, NotaFiscalRepository>();
            services.AddScoped<IArquivoService, ArquivoXmlService>();


            return services;
        }
    }
}
