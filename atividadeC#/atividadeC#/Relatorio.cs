using System;

class Relatorio : Documento, IImprimivel
{
    public Relatorio(string titulo) : base(titulo)
    {
    }

    public override void Processar()
    {
        Console.WriteLine("Processando relatório...");
    }

    public void Imprimir()
    {
        Console.WriteLine("Imprimindo relatório...");
    }
}