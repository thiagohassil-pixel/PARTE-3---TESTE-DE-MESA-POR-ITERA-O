using System;
using System.Collections.Generic;

namespace Problema7
{
    
    class PeriodoRendimento
    {
        public int Periodo { get; set; }
        public double SaldoInicial { get; set; }
        public double Resgate { get; set; }
        public double RendimentoMes { get; set; }
        public double Rendimento { get; set; }
        public double SaldoFinal { get; set; }
    }

        class Investimento
    {
        public double ValorPresente { get; set; }   // Valor investido inicialmente
        public double TaxaJuros { get; set; }        // Taxa de juros ao mês (ex: 0.02 = 2%)
        public int NumeroPeriodos { get; set; }      // Quantidade de meses a simular
        public double Resgate { get; set; }          // Valor do resgate
        public int MesResgate { get; set; }          // Mês em que ocorre o resgate

        private List<PeriodoRendimento> tabela = new List<PeriodoRendimento>();

        public Investimento(double valorPresente, double taxaJuros, int numeroPeriodos,
                             double resgate, int mesResgate)
        {
            ValorPresente = valorPresente;
            TaxaJuros = taxaJuros;
            NumeroPeriodos = numeroPeriodos;
            Resgate = resgate;
            MesResgate = mesResgate;
        }

       
        public void CalcularTabela()
        {
            tabela.Clear();
            double saldoInicial = ValorPresente;

            for (int periodo = 1; periodo <= NumeroPeriodos; periodo++)
            {
                double resgateDoMes = (periodo == MesResgate) ? Resgate : 0.0;
                double rendimentoMes = saldoInicial * TaxaJuros;
                double rendimento = saldoInicial + rendimentoMes - resgateDoMes;
                double saldoFinal = rendimento;

                tabela.Add(new PeriodoRendimento
                {
                    Periodo = periodo,
                    SaldoInicial = saldoInicial,
                    Resgate = resgateDoMes,
                    RendimentoMes = rendimentoMes,
                    Rendimento = rendimento,
                    SaldoFinal = saldoFinal
                });

               
                saldoInicial = saldoFinal;
            }
        }

        
        public double SaldoLiquidoRestante()
        {
            if (tabela.Count == 0) CalcularTabela();
            return tabela[tabela.Count - 1].SaldoFinal;
        }

        
        public void ExibirTabela()
        {
            if (tabela.Count == 0) CalcularTabela();

            Console.WriteLine("{0,-8}{1,15}{2,12}{3,15}{4,15}{5,15}",
                "PERIODO", "SALDO INICIAL", "RESGATE", "RENDIMENTO M", "RENDIMENTO", "SALDO FINAL");

            foreach (var p in tabela)
            {
                Console.WriteLine("{0,-8}{1,15:C2}{2,12:C2}{3,15:C2}{4,15:C2}{5,15:C2}",
                    p.Periodo, p.SaldoInicial, p.Resgate, p.RendimentoMes, p.Rendimento, p.SaldoFinal);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            System.Threading.Thread.CurrentThread.CurrentCulture =
                new System.Globalization.CultureInfo("pt-BR");

            
            double valorPresenteInvestido = 4000.00;
            double taxaDeJuros = 0.05;      
            int numeroPeriodos = 9;         
            double resgate = 100.00;
            int mesResgate = 5;             

            Investimento investimento = new Investimento(
                valorPresenteInvestido, taxaDeJuros, numeroPeriodos, resgate, mesResgate);

            investimento.CalcularTabela();
            investimento.ExibirTabela();

            Console.WriteLine();
            Console.WriteLine("RESPOSTAS:");
            Console.WriteLine("Saldo Líquido Restante: {0:C2}", investimento.SaldoLiquidoRestante());

            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}