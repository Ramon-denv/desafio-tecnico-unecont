
using DesafioTecnicoUnecont.Domain.Dto;
using DesafioTecnicoUnecont.Domain.Entity;
using DesafioTecnicoUnecont.Domain.Interface.Service;
using DesafioTecnicoUnecont.Domain.Mapper;
using Microsoft.AspNetCore.Mvc;

namespace DesafioTecnicoUnecont.Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotaFiscalController : ControllerBase
    {
        private readonly INotaFiscalService _service;
        private readonly IArquivoService _arquivoService;
        public NotaFiscalController(INotaFiscalService service,
                                    IArquivoService arquivoService)
        {
            _service = service;
            _arquivoService = arquivoService;
        }

        [HttpPost("inserirnotafiscalxml")]
        [RequestSizeLimit(10_000_000)]
        public async Task<IActionResult> InserirNotaFiscalXml([FromForm] IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("Arquivo XML é obrigatório.");

                var nota = await _arquivoService.DeserializeXml<NotaFiscalXmlDto>(file);

                var result = await _service.AddAsync(nota.ToEntity());

                return Ok(result.ToDto());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao processar o XML: {ex.Message}");
            }
        }


        [HttpPost("inserirvariasnotasfiscaisxml")]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> InserirVariasNotasFiscaisXml([FromForm] List<IFormFile> files)
        {
            try
            {
                if (files == null)
                    return BadRequest("Arquivo XML é obrigatório.");
                string erros = string.Empty;
                var listNotasFiscaisSalvas = new List<NotaFiscalResponseDto>();
                foreach (var file in files)
                {
                    var nota = await _arquivoService.DeserializeXml<NotaFiscalXmlDto>(file);
                    if (nota == null)
                    {
                        erros += $"Ocorreu um erro ao salvar o arquivo: {file.Name} {Environment.NewLine}";
                        continue;
                    }
                    var result = await _service.AddAsync(nota.ToEntity());
                    if (result == null)
                    {
                        erros += $"Ocorreu um erro ao salvar a nota fiscal do arquivo: {file.Name} {Environment.NewLine} Tente novamente. {Environment.NewLine}";
                        continue;
                    }
                    listNotasFiscaisSalvas.Add(result.ToDto());
                }
                if(erros != string.Empty)
                {
                    if (listNotasFiscaisSalvas.Count > 0)
                        return Ok(new
                        {
                            Erros = $"Ocorreram erros durante o salvamento das notas fiscais. Erros: {erros}",
                            data = listNotasFiscaisSalvas
                        });
                    else
                        throw new InvalidOperationException(erros);
                }
                    
                return Ok(listNotasFiscaisSalvas);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao processar o XML: {ex.Message}");
            }
        }
    }
}
