
using AulaPoo08.Exercicio1;
using AulaPoo08.Exercicio3;
using AulaPoo08.Exercicio4;
using AulaPoo08.Exercicio5;
using AulaPoo08.Exercicio6;
using AulaPoo08.Exercicio7;
using AulaPoo08.Exercicio8;
using AulaPoo08.Exercicio9;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    List<IAnimal> animais = new List<IAnimal>
            //{
            //    new Cachorro(),
            //    new Gato(),
            //    new Passaro()
            //};


            //    foreach (var animal in animais)
            //    {
            //        animal.Falar();
            //        animal.Mover();
            //        Console.WriteLine("-------------------");
            //    }

            //    List<IReprodutorMultimidia> reprodutores = new List<IReprodutorMultimidia>
            //{
            //    new PlayerMP3(),
            //    new PlayerVideo(),
            //    new PlayerStreaming()
            //};

            //    foreach (var reprodutor in reprodutores)
            //    {
            //        Console.WriteLine($"=== Testando: {reprodutor.GetType().Name} ===");
            //        reprodutor.Play();
            //        reprodutor.Avancar(15);
            //        reprodutor.Pause();
            //        reprodutor.Stop();
            //        Console.WriteLine();
            //    }

            //List<IProcessadorPagamento> meiosDePagamento = new List<IProcessadorPagamento>
            //{
            //    new ProcessadorCartaoCredito("1234432156789876"),
            //    new ProcessadorPayPal("usuario@email.com"),
            //    new ProcessadorBoleto()
            //};

            //decimal valorCompra = 250.50m;

            //foreach (var pagamento in meiosDePagamento)
            //{
            //    Console.WriteLine("========================================");
            //    pagamento.ProcessarPagamento(valorCompra);
            //    Console.WriteLine("--- Tentando cancelar ---");
            //    pagamento.CancelarPagamento();
            //    Console.WriteLine();
            //}
            //    var meiosDeTransporte = new List<ITransporte>
            //{
            //    new Carro(),
            //    new Aviao(),
            //    new Trem()
            //};


            //    foreach (var transporte in meiosDeTransporte)
            //    {
            //        transporte.IniciarViagem("São Paulo");
            //        transporte.FinalizarViagem();
            //        Console.WriteLine(new string('-', 40));
            //    }


            //    List<INotificador> notificadores = new List<INotificador>
            //{
            //    new NotificadorEmail(),
            //    new NotificadorSMS(),
            //    new NotificadorWhatsapp()
            //};


            //    string destinatario = "cliente@email.com / (11) 99999-8888";
            //    string mensagemTeste = "Olá! Sua presença no evento foi confirmada com sucesso.";

            //    Console.WriteLine("--- ENVIANDO CONFIRMAÇÃO DE PRESENÇA ---\n");


            //    foreach (var notificador in notificadores)
            //    {
            //        notificador.EnviarMensagem(destinatario, mensagemTeste);
            //    }
            //var carrinho = new CarrinhoDeCompras();

            //var livro = new ProdutoLivro("C# Guia do Desenvolvedor", 80.00m);
            //var eletronico = new ProdutoEletronico("Smartphone Galaxy", 1500.00m);
            //var movel = new ProdutoMovel("Sofá 3 Lugares", 1200.00m);

            //carrinho.AdicionarItem(livro);
            //carrinho.AdicionarItem(eletronico);
            //carrinho.AdicionarItem(movel);

            //decimal distancia = 50.0m;

            //Console.WriteLine($"--- Detalhes do Frete para {distancia} Km ---");
            //Console.WriteLine($"Livro ({livro.Nome}): R$ {livro.CalcularFrete(distancia):F2}");
            //Console.WriteLine($"Eletrônico ({eletronico.Nome}): R$ {eletronico.CalcularFrete(distancia):F2}");
            //Console.WriteLine($"Móvel ({movel.Nome}): R$ {movel.CalcularFrete(distancia):F2}");
            //Console.WriteLine(new string('-', 45));

            //decimal freteTotal = carrinho.CalcularFreteTotal(distancia);
            //Console.WriteLine($"VALOR TOTAL DO FRETE: R$ {freteTotal:F2}");

            //    var dragao = new Dragao();
            //    var mago = new Mago();
            //    var paladino = new Paladino();

            //    List<IAtacavel> atacantes = new List<IAtacavel>
            //{
            //    dragao,
            //    mago,
            //    paladino
            //};

            //    Console.WriteLine("--- EXECUTANDO ATAQUES EM LOTE ---");
            //    ExecutarAtaquesEmLote(atacantes);

            //    Console.WriteLine("\n--- HABILIDADES ESPECÍFICAS DE CADA UM ---");

            //    List<IVoador> voadores = new List<IVoador> { dragao, paladino };
            //    foreach (var voador in voadores)
            //    {
            //        voador.Voar();
            //    }
            //}

            //public static void ExecutarAtaquesEmLote(List<IAtacavel> atacantes)
            //{
            //    foreach (var atacante in atacantes)
            //    {
            //        atacante.Atacar();
            //    }
         
                IFonteDados fonteBanco = new FonteBancoDados();
                IExportadorRelatorio exportadorPDF = new ExportadorPDF();

                GeradorRelatorio gerador1 = new GeradorRelatorio(fonteBanco, exportadorPDF);
                gerador1.Processar();

                IFonteDados fonteApi = new FonteApiExterna();
                IExportadorRelatorio exportadorJson = new ExportadorJSON();

                GeradorRelatorio gerador2 = new GeradorRelatorio(fonteApi, exportadorJson);
                gerador2.Processar();

        }
    }
}

