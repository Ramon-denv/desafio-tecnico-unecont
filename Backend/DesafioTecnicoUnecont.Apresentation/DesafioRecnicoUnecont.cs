using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioTecnicoUnecont.Apresentation
{
    public class DesafioRecnicoUnecont
    {
        public static void Main(string[] args)
        {
            try
            {
                ExecutaPrograma();
            }
            catch(Exception ex)
            {
                ExibirMensagem($"Ocorreu um erro durante a execução do programa. {Environment.NewLine} Erro: {ex.Message}");
            }
            

        }

        private static void ExecutaPrograma()
        {
            var opcao = string.Empty;
            do
            {
                ExibirMenu();
                opcao = Console.ReadLine() ?? string.Empty;
                switch (opcao)
                {
                    case "1":
                        InserirNotaFiscal();
                        break;
                    case "2":
                        ExibirMensagem("Saindo do sistema..."); 
                        break;
                    default:
                        continue;
                }
                
            } while (!opcao.Equals("2"));

        }

        private static void InserirNotaFiscal()
        {
            ExibirMensagem("Informe o caminho do arquivo no formato: C:\\CaminhoDoArquivo");
            var caminhoArquivo = LerEntrada();
            if(caminhoArquivo == string.Empty)
            {
                ExibirMensagem("Não foi possível identificar o caminho do arquivo. Tente novamente.");
                return;
            }
            // Chama Serviço para salver nota fiscal
           
        }

        private static void ExibirMenu()
        {
            ExibirMensagem("Bem-vindo ao Desafio Técnico Unecont!");
            ExibirMensagem("Selecione uma opção:");
            ExibirMensagem("1 - Incluir Nota Fiscal");
            ExibirMensagem("2 - Sair");
        }

        private static string LerEntrada()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        private static void ExibirMensagem(string mensagem)
        {
            Console.WriteLine(mensagem);
        }
    }
}
