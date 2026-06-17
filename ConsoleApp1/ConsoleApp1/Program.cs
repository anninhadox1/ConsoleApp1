using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;

            while (opcao != 10)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(@"
░██████╗██╗░██████╗████████╗███████╗███╗░░░███╗░█████╗░  ██████╗░███████╗
██╔════╝██║██╔════╝╚══██╔══╝██╔════╝████╗░████║██╔══██╗  ██╔══██╗██╔════╝
╚█████╗░██║╚█████╗░░░░██║░░░█████╗░░██╔████╔██║███████║  ██║░░██║█████╗░░
░╚═══██╗██║░╚═══██╗░░░██║░░░██╔══╝░░██║╚██╔╝██║██╔══██║  ██║░░██║██╔══╝░░
██████╔╝██║██████╔╝░░░██║░░░███████╗██║░╚═╝░██║██║░░██║  ██████╔╝███████╗
╚═════╝░╚═╝╚═════╝░░░░╚═╝░░░╚══════╝╚═╝░░░░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚══════╝

░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░");
                Console.ResetColor();
                Console.WriteLine("\n Seja muito bem vindo!\n");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\n 1 - Cadastro de Animes");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n 2 - Cadastro de Supers");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\n 3 - Cadastro de séries");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n 4 - Cadastro de locadora de VHS");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\n 5 - Cadastro de oficina mecânica");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n 6 - Cadastro de livros");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\n 7 - Cadastro de restaurante cardapio");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n 8 - Cadastro de jogos");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\n 9 - Cadastro de músicas");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n 10 - SAIR");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("\n Digite a opção escolhida: ");
                Console.ResetColor();
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        cadastroanimes();
                        break;

                    case 2:
                        cadastrosupers();
                        break;

                    case 3: CadastroSeries();
                        break;

                    case 4: CadastroLocadoraVHS();
                        break;

                    case 5:
                        Cadastrooficinamecanica();
                        break;

                    case 6:Cadastrolivros();
                        break;

                    case 7:Cadastrorestaurante();
                        break;

                    case 8: Cadastrojogos();                          
                        break;

                    case 9:
                        CadastroMusicas();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Clear();
                        Console.WriteLine("\n \r\n████████╗░█████╗░██╗░░██╗░█████╗░██╗░░░██╗███████╗██╗███╗░░██╗██╗░░██╗░█████╗░\r\n╚══██╔══╝██╔══██╗██║░░██║██╔══██╗██║░░░██║╚════██║██║████╗░██║██║░░██║██╔══██╗\r\n░░░██║░░░██║░░╚═╝███████║███████║██║░░░██║░░███╔═╝██║██╔██╗██║███████║██║░░██║\r\n░░░██║░░░██║░░██╗██╔══██║██╔══██║██║░░░██║██╔══╝░░██║██║╚████║██╔══██║██║░░██║\r\n░░░██║░░░╚█████╔╝██║░░██║██║░░██║╚██████╔╝███████╗██║██║░╚███║██║░░██║╚█████╔╝\r\n░░░╚═╝░░░░╚════╝░╚═╝░░╚═╝╚═╝░░╚═╝░╚═════╝░╚══════╝╚═╝╚═╝░░╚══╝╚═╝░░╚═╝░╚════╝░");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        break;

                }

            }
        }
        static void cadastroanimes()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░█████╗░███╗░░██╗██╗███╗░░░███╗███████╗░██████╗
██╔══██╗████╗░██║██║████╗░████║██╔════╝██╔════╝
███████║██╔██╗██║██║██╔████╔██║█████╗░░╚█████╗░
██╔══██║██║╚████║██║██║╚██╔╝██║██╔══╝░░░╚═══██╗
██║░░██║██║░╚███║██║██║░╚═╝░██║███████╗██████╔╝
╚═╝░░╚═╝╚═╝░░╚══╝╚═╝╚═╝░░░░░╚═╝╚══════╝╚═════╝░");
            Console.WriteLine("\n Digite o título do anime: ");
            string tituloAnimes = Console.ReadLine();

            Console.WriteLine("\n Digite a qnt de episodios: ");
            double qntAnimes = int.Parse(Console.ReadLine());

            Console.WriteLine("\n Digite o ano do anime: ");
            string anoAnime = Console.ReadLine();

            Console.WriteLine("\n Digite o personagem principal: ");
            string personagemAnime = Console.ReadLine();

            Console.WriteLine("\n Digite a clasificacao do anime: ");
            string classificacaoAnime = Console.ReadLine();

            Console.WriteLine("\n Digite a categoria: ");
            string categoriaAnime = Console.ReadLine();

            Console.WriteLine("\n Digite a avaliacao do anime: ");
            string avaliacaoAnime = Console.ReadLine();


        }



        static void cadastrosupers()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ░██████╗██╗░░░██╗██████╗░███████╗██████╗░░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔════╝██║░░░██║██╔══██╗██╔════╝██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ╚█████╗░██║░░░██║██████╔╝█████╗░░██████╔╝╚█████╗░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ░╚═══██╗██║░░░██║██╔═══╝░██╔══╝░░██╔══██╗░╚═══██╗
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝╚██████╔╝██║░░░░░███████╗██║░░██║██████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░░╚═════╝░╚═╝░░░░░╚══════╝╚═╝░░╚═╝╚═════╝░");

            Console.WriteLine("\n Digite o nome poder : ");
            string nomesupers = Console.ReadLine();

            Console.WriteLine("\n Digite o apelido do poder : ");
            double apelidosupers = int.Parse(Console.ReadLine());

            Console.WriteLine("\n Digite a clasificacao: ");
            string classificacaosupers = Console.ReadLine();

            Console.WriteLine("\n Digite a categoria: ");
            string categoriasupers = Console.ReadLine();

            Console.WriteLine("\n Digite a avaliacao: ");
            string avaliacaosupers = Console.ReadLine();

        }
        static void CadastroSeries()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █▀ █▀▀ █▀█ █ █▀▀ █▀
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   ▄█ ██▄ █▀▄ █ ██▄ ▄█");
            Console.WriteLine("\n Digite o nome : ");
            string nomeSeries = Console.ReadLine();

            Console.WriteLine("\n Digite o apelido : ");
            string apelidoSerie = Console.ReadLine();

            Console.WriteLine("\n Digite a altura : ");
            string alturaSeries = Console.ReadLine();

            Console.WriteLine("\n Digite o gênero: "); string gêneroSerie = Console.ReadLine();


        }



        static void CadastroLocadoraVHS()

        {

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █░░ █▀█ █▀▀ ▄▀█ █▀▄ █▀█ █▀█ ▄▀█   █░█ █░█ █▀
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   █▄▄ █▄█ █▄▄ █▀█ █▄▀ █▄█ █▀▄ █▀█   ▀▄▀ █▀█ ▄█");

            string nomevhs = Console.ReadLine();


            Console.WriteLine("\n Digite a data do vhs: ");
            string datavhs = Console.ReadLine();


            Console.WriteLine("\n a categoria do vhs: ");
            string categoriavhs = Console.ReadLine();


            Console.WriteLine("\n Digite o ano: "); string anovhs = Console.ReadLine();
        }

        static void Cadastrooficinamecanica()

        {

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █▀█ █▀▀ █ █▀▀ █ █▄░█ ▄▀█   █▀▄▀█ █▀▀ █▀▀ ▄▀█ █▄░█ █ █▀▀ ▄▀█
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   █▄█ █▀░ █ █▄▄ █ █░▀█ █▀█   █░▀░█ ██▄ █▄▄ █▀█ █░▀█ █ █▄▄ █▀█");
            Console.WriteLine("\n Digite o nome: ");
            string nomeOficina = Console.ReadLine();

            Console.WriteLine("\n Digite a peça: ");
            string peçaOficina = Console.ReadLine();

            Console.WriteLine("\n Digite o codigo: ");
            string codigoOficina = Console.ReadLine();

            Console.WriteLine("\n Digite o valor: ");
            string valorOficina = Console.ReadLine();


        }
        static void Cadastrolivros()

        {

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █░░ █ █░█ █▀█ █▀█ █▀
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▄ █ ▀▄▀ █▀▄ █▄█ ▄█");

            Console.WriteLine("\n Digite o nome: ");
            string nomelivro = Console.ReadLine();

            Console.WriteLine("\n Digite datadeemprestimo: ");
            string dataemprestimo = Console.ReadLine();

            Console.WriteLine("\n Digite o genero: ");
            string generolivro = Console.ReadLine();

            Console.WriteLine("\n Digite o valor: ");
            string valorlivros = Console.ReadLine();
        }

            static void Cadastrojogos()
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   ░░█ █▀█ █▀▀ █▀█ █▀
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄█ █▄█ █▄█ █▄█ ▄█");
                Console.WriteLine("\n Digite o nome: ");
                string nomejogo = Console.ReadLine();

                Console.WriteLine("\n Digite datadelançamento: ");
                string datalancamento = Console.ReadLine();

                Console.WriteLine("\n Digite o genero: ");
                string generojogo = Console.ReadLine();

                Console.WriteLine("\n Digite a plataforma: ");
                string plataformajogos = Console.ReadLine();

            }
        
            static void Cadastrorestaurante()

            {

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀█ █▀▀ █▀ ▀█▀ ▄▀█ █░█ █▀█ ▄▀█ █▄░█ ▀█▀ █▀▀
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▀▄ ██▄ ▄█ ░█░ █▀█ █▄█ █▀▄ █▀█ █░▀█ ░█░ ██▄");

                Console.WriteLine("\n Digite o nome: ");

                string nomeRestaurante = Console.ReadLine();
                Console.WriteLine("\n Digite a data do VHs: ");
                string mesaRestaurante = Console.ReadLine();
                Console.WriteLine("\n Digite o codigo pedido: ");

            }
        
            static void CadastroMusicas()

            {

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █▀▄▀█ █░█ █▀ █ █▀▀ ▄▀█ █▀
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   █░▀░█ █▄█ ▄█ █ █▄▄ █▀█ ▄█");

                Console.WriteLine("\n Digite o nome: ");

                string nomeMusica = Console.ReadLine();


                Console.WriteLine("\n Digite a data: ");

                string dataMusica = Console.ReadLine();


                Console.WriteLine("\n Digite o codigo: ");

                string codigoMusica = Console.ReadLine();


                Console.WriteLine("\n Digite o gênero: ");

                string gêneroMusica = Console.ReadLine();


            }
        }
    }


