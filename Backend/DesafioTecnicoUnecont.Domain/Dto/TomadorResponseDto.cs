namespace DesafioTecnicoUnecont.Domain.Dto
{
    public class TomadorResponseDto
    {
        public TomadorResponseDto(int id, string? cnpj)
        {
            Id = id;
            Cnpj = cnpj;
        }

        public int Id { get; set; }
        public string? Cnpj { get; set; }
    }
}