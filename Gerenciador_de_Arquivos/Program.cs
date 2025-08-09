using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Dynamic;
using System.Linq.Expressions;
namespace Gerenciador_de_Arquivos
{
    internal class Program
    {
        static void Tecla() //função para exibir mensagem de prosseguir junto com tecla
        {
            Console.WriteLine();
            Console.WriteLine("Digite qualquer tecla para continuar...");
            Console.ReadKey();
        }
        static void SairDoPrograma() //função para sair da aplicação
        {
            Console.WriteLine("Finalizando sessão.");
            Tecla();
            Environment.Exit(0);
        }
        static void CriacaoPasta(string caminho) //função para criar pasta ou sobreescrever já existente
        {
            try
            {
                Console.Write("Digite o nome da nova pasta: ");
                string NovaPasta = Console.ReadLine();
                string NovaPastaCaminho = Path.Combine(caminho, NovaPasta);
                if (Directory.Exists(NovaPastaCaminho))
                {
                    Console.WriteLine("Nome de pasta já utilizado, deseja sobrescrever sobre a pasta já criada? \n1 - Sim \n2 - Não");
                    int opcao = int.Parse(Console.ReadLine());
                    switch (opcao)
                    {
                        case 1:
                            Directory.Delete(NovaPastaCaminho, true);
                            Directory.CreateDirectory(NovaPastaCaminho);
                            Console.WriteLine($"Nova pasta '{NovaPasta}' sobreescrita!");
                            Environment.Exit(0);
                            break;
                        case 2:
                            Console.WriteLine("A pasta não foi criada. Retomando operação");
                            Tecla();
                            return;
                    }
                }
                else
                {
                    Directory.CreateDirectory(NovaPastaCaminho);
                    Console.WriteLine("Nova Pasta Criada!");
                    Tecla();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }
        static void RenomeacaoPasta(string caminho, bool continuar) //função para renomear pasta
        {
            try
            {
                do
                {
                    Console.Write("Digite a pasta que deseja renomear: ");
                    string PastaSeraRenomeada = Console.ReadLine();

                    Console.Write("Digite o novo nome para a pasta: ");
                    string NovoNomePasta = Console.ReadLine();

                    string[] subdiretorios = Directory.GetDirectories(caminho);                  

                    foreach (string subdiretorio in subdiretorios)
                    {
                        if (Path.GetFileName(subdiretorio).Equals(PastaSeraRenomeada, StringComparison.OrdinalIgnoreCase))
                        {
                            string novoCaminhoCompleto = Path.Combine(caminho, NovoNomePasta);

                            if (Directory.Exists(novoCaminhoCompleto))
                            {
                                Console.WriteLine($"Desculpe, a pasta '{NovoNomePasta}' já existe. Escolha outro nome.");
                                continuar = true;                                
                            }
                            else
                            {
                                Directory.Move(subdiretorio, novoCaminhoCompleto);
                                Console.WriteLine($"Pasta renomeada de '{PastaSeraRenomeada}' para '{NovoNomePasta}' com sucesso!");
                                Tecla();
                                continuar = false;                             
                                Tecla();
                                break;
                            }
                        }
                    }                  
                } while (continuar);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }



        static void ConsultaDePasta(string caminho, string pasta, string PastaCaminho) //função para achar pasta ou criar pasta
        {
            try
            {
                if (!Directory.Exists(PastaCaminho))
                {
                    try
                    {
                        Console.WriteLine($"Pasta não existente. Deseja criar pasta '{pasta}'?  ");
                        Console.WriteLine("1 - Sim \n2 - Não");
                        int opcao = int.Parse(Console.ReadLine());
                        switch (opcao)
                        {
                            case 1:
                                Directory.CreateDirectory(PastaCaminho);
                                Console.WriteLine("Pasta criada!");
                                break;
                            case 2:
                                Console.Clear();
                                Console.WriteLine("A Pasta não foi criada.");
                                Environment.Exit(0);
                                Tecla();
                                break;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("ERRO: Formato de resposta Inválida");
                        Console.ReadKey();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ocorreu um erro: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("Pasta encontrada! Como deseja seguir: ");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }



        static void ConteudoPasta(string caminho, string pasta, string PastaCaminho)//função apra exibir conteudo de uma pasta
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== CONTEÚDO DA PASTA ===");

                Console.WriteLine(" - ARQUIVOS - ");
                string[] arquivos = Directory.GetFiles(PastaCaminho);
                foreach (string arquivo in arquivos)
                {
                    Console.WriteLine(arquivo);
                }

                Console.WriteLine(" - PASTAS - ");
                string[] diretórios = Directory.GetDirectories(PastaCaminho);
                foreach (String diretório in diretórios)
                {
                    Console.WriteLine(diretório);
                }
                Tecla();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }

        static void MoverPasta(string caminho, string pasta, string PastaCaminho) //função para mover conteúdo de uma pasta para outra
        {
            try
            {
                Console.Clear();
                Console.Write($"Mover pasta '{pasta}' para qual outra pasta: ");
                string DestinoMover = Console.ReadLine();

                string NovoDestinoMover = Path.Combine(caminho, DestinoMover);
               
                    string PastaNovoDestino = Path.Combine(NovoDestinoMover, pasta);
                    Directory.Move(PastaCaminho, PastaNovoDestino);
                    Console.WriteLine("Pasta Movida com sucesso!");
                    Tecla();
                    Environment.Exit(0);              
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }

        static void CopiarPasta(string caminho, string pasta, string PastaCaminho) //função para copiar conteúdo de uma pasta para outra
        {
            try
            {
                Console.Clear();
                Console.Write($"Copiar pasta '{pasta}' para qual outra pasta: ");
                string DestinoCopiar = Console.ReadLine();

                string NovoDestinoCopiar = Path.Combine(caminho, DestinoCopiar);

                    foreach (string arquivo in Directory.GetFiles(PastaCaminho))
                    {
                        string destinoArquivo = Path.Combine(NovoDestinoCopiar, Path.GetFileName(arquivo));
                        File.Copy(arquivo, destinoArquivo, true);
                    }
                    foreach (string diretorio in Directory.GetDirectories(PastaCaminho))
                    {
                        string destinoDiretorioCopiar = Path.Combine(NovoDestinoCopiar, Path.GetFileName(diretorio));
                        Directory.CreateDirectory(destinoDiretorioCopiar);
                        foreach (string arquivo in Directory.GetFiles(diretorio))
                        {
                            string destinoArquivoDoDiretorio = Path.Combine(destinoDiretorioCopiar, Path.GetFileName(arquivo));
                            File.Copy(arquivo, destinoArquivoDoDiretorio, true);
                        }
                    }
                    Console.WriteLine("Pasta e seus componentes copiados com sucesso!");
                    Tecla();
                    Environment.Exit(0);              
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }

        static void InformacoesPasta(string PastaCaminho) //função para exibir dados de uma pasta
        {
            try
            {
                DirectoryInfo InfoPasta = new DirectoryInfo(PastaCaminho);

                Console.WriteLine($"Nome: {InfoPasta.Name}");
                Console.WriteLine($"Data de criação: {InfoPasta.CreationTime.ToShortDateString()}");
                Console.WriteLine($"Última modificação: {InfoPasta.LastAccessTime}");

                long tamanho = 0;

                foreach (FileInfo arquivo in InfoPasta.GetFiles())
                {
                    tamanho += arquivo.Length;
                }
                foreach (DirectoryInfo diretorio in InfoPasta.GetDirectories())
                {
                    foreach (FileInfo arquivo in diretorio.GetFiles())
                    {
                        tamanho += arquivo.Length;
                    }
                }
                Console.WriteLine($"Tamanho da Pasta: {tamanho} bytes");

                Tecla();
                Environment.Exit(0);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }

        static void CriarArquivo(string caminho) //função para a criação de arquivos .txt
        {
            try
            {
                Console.Clear();
                Console.Write("Digite o nome desejado para o arquivo: ");
                string nome = Console.ReadLine();
                string arquivoNovo = Path.Combine(caminho, nome + ".txt");

                if (File.Exists(arquivoNovo))
                {
                    Console.WriteLine($"O nome '{nome}' já está sendo usado. Deseja sobreescrever (s/n)? ");
                    string resp = Console.ReadLine().ToLower();

                    if (resp == "n")
                    {
                        Console.WriteLine("Escolha outro nome, por favor.");
                    }
                    else
                    {
                        File.Create(arquivoNovo).Close();
                        Console.WriteLine($"Arquivo {nome}.txt criado com sucesso!");
                    }
                }
                else
                {
                    File.Create(arquivoNovo).Close();
                    Console.WriteLine($"Arquivo {nome}.txt criado com sucesso!");
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }

            Tecla();
        }

        static void RenomearArquivo(string caminho) //função para renomeação de arquivos
        {
            Console.Clear();
            Console.Write("Digite o nome do arquivo que deseja renomear: ");
            string nomeAtual = Console.ReadLine();
            string CaminhoNomeAtual = Path.Combine(caminho, nomeAtual + ".txt");

            Console.Write("Digite o novo nome do arquivo: ");
            string nomeNovo = Console.ReadLine();
            string CaminhoNomeNovo = Path.Combine(caminho, nomeNovo + ".txt");

            try
            {
                File.Move(CaminhoNomeAtual, CaminhoNomeNovo);
                Console.WriteLine("Arquivo Renomeado com sucesso");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
            Tecla();
        }

        static void ExclusaoDeArquivo(string caminho) //função para a exclusão de arquivos
        {
            try
            {
                Console.Clear();
            Console.WriteLine("Digite o nome do arquivo que deseja excluir: ");
            string nomeExcluir = Console.ReadLine();
            string caminhoExcluir = Path.Combine(caminho, nomeExcluir + ".txt");
                
                File.Delete(caminhoExcluir);
                Console.WriteLine("Arquivo excluirdo com sucesso!");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
            Tecla();
        }

        static void LerEditarArquivo(string caminho)//função para ler e editar um arquivo
        {
            try
            {
                Console.Write("Qual arquivo deseja ler: ");
                string nomeLer = Console.ReadLine();
                string caminhoLer = Path.Combine(caminho, nomeLer + ".txt");

                Console.Clear();
                using (StreamReader Leitor = new StreamReader(caminhoLer))
                {
                    string texto;
                    while ((texto = Leitor.ReadLine()) != null)
                    {
                        Console.WriteLine(texto);
                    }
                }
                Console.WriteLine();


                Console.WriteLine("\nDeseja adicionar conteúdo para esse arquivo (s/n)? ");
                string resp2 = Console.ReadLine();

                if (resp2 == "s")
                {
                    Console.Clear();
                    Console.WriteLine("Digite o texto a ser adicionado e em seguida aperte a tecla 'ENTER': \n");
                    string textoAdd = Console.ReadLine();

                    File.AppendAllText(caminhoLer, "\n" + textoAdd + Environment.NewLine);
                    Console.WriteLine("Clique qualquer tecla para ler novo texto");
                    Console.ReadKey();

                    using (StreamReader Leitor = new StreamReader(caminhoLer))
                    {
                        string texto;
                        while ((texto = Leitor.ReadLine()) != null)
                        {
                            Console.WriteLine(texto);
                        }
                    }
                    Tecla();
                }
                else
                {
                    Console.WriteLine("\n\nNenhum texto será adicionado");
                    Tecla();
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ERRO: Arquivo desejado não encontrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }

        static void Main(string[] args)//função principal com os consoles 
        {
            string caminho = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);//caminho padrão ao desktop criado

            Console.Write("Olá! Deseja manipular aquivos ou pastas: \n1 - Pastas \n2 - Arquivos \n");//usuário selecionar se deseja trabalhar com pastas ou arquivos
            Console.Write("Digite o número da operação: ");
            int resposta = int.Parse(Console.ReadLine());
            try
            {
                if (resposta == 1)
                {
                    bool continuar = true;
                    while (continuar)
                    {
                        Console.Clear();
                        Console.Write("Digite o nome da pasta que deseja consultar: ");//consulta a pasta que deseja trabalhar e verifica sua existencia
                        string pasta = Console.ReadLine();
                        string PastaCaminho = Path.Combine(caminho, pasta);

                        ConsultaDePasta(caminho, pasta, PastaCaminho);

                        try
                        {
                            Console.WriteLine($"\n1 - Manipular pasta selecionada '{pasta}' \n2 - Criar nova pasta \n3 - Renomear pasta já existente \n4 - Sair"); //opções de operações com pastas gerais
                            Console.Write("Digite o número da operação: ");
                            int operacao = int.Parse(Console.ReadLine()); //aqui cabe uma exceção de tipo

                            switch (operacao)
                            {
                                case 1:
                                    try
                                    {
                                        Console.Clear();
                                        Console.WriteLine($"Que tipo de manipulação deseja: \n1 - Mostrar conteúdo da pasta '{pasta}' \n2 - Mover Pasta '{pasta}' para um outro diretório \n3 - Copiar Pasta '{pasta}' para outro diretório \n4 - Mostrar informações da pasta '{pasta}' \n\nDigite o número da operação desejada: ");
                                        int opcao = int.Parse(Console.ReadLine());//opções de operações com pasta específica
                                        switch (opcao)
                                        {
                                            case 1:
                                                ConteudoPasta(caminho, pasta, PastaCaminho);
                                                break;

                                            case 2:
                                                MoverPasta(caminho, pasta, PastaCaminho);
                                                break;

                                            case 3:
                                                CopiarPasta(caminho, pasta, PastaCaminho);
                                                break;

                                            case 4:
                                                InformacoesPasta(PastaCaminho);
                                                break;
                                        }
                                    }
                                    catch (FormatException)
                                    {
                                        Console.WriteLine("ERRO: Formato de resposta Inválida");
                                        Console.ReadKey();
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Ocorreu um erro: {ex.Message}");
                                    }
                                    break;
                                case 2:
                                    CriacaoPasta(caminho);
                                    break;
                                case 3:
                                    RenomeacaoPasta(caminho, continuar);
                                    continue;
                                case 4:
                                    SairDoPrograma();
                                    break;
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("ERRO: Formato de resposta Inválida");
                            Console.ReadKey();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ocorreu um erro: {ex.Message}");
                        }
                    }
                }
                if (resposta == 2)
                {
                    try
                    {
                        Console.Write("\nQual operação deseja realizar: \n1 - Criar Arquivo \n2 - Renomear arquivo \n3 - Excluir Arquivo \n4 - Ler e Editar arquivo \n5 - Sair \nDigite o número da operação desejada: ");
                        int operacao = int.Parse(Console.ReadLine());//opções para a manipulação de arquivos

                        switch (operacao)
                        {
                            case 1:
                                CriarArquivo(caminho);
                                break;

                            case 2:
                                RenomearArquivo(caminho);
                                break;

                            case 3:
                                ExclusaoDeArquivo(caminho);
                                break;

                            case 4:
                                LerEditarArquivo(caminho);
                                break;
                            case 5:
                                SairDoPrograma();
                                break;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("ERRO: Formato de resposta Inválida");
                        Console.ReadKey();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ocorreu um erro: {ex.Message}");
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("ERRO: Formato de resposta Inválida");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }
    }
}
    
            
        
    





           
            
    
            
            

            
        
    

