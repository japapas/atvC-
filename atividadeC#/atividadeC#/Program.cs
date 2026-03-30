using System;

class Program
{
    static void Main(string[] args)
    {
        Relatorio relatorio = new Relatorio("Relatório Financeiro");
        Contrato contrato = new Contrato("Contrato de Prestação");

        relatorio.ExibirTitulo();
        relatorio.Processar();
        relatorio.Imprimir();

        Console.WriteLine();

        contrato.ExibirTitulo();
        contrato.Processar();
        contrato.Imprimir();
    }
}