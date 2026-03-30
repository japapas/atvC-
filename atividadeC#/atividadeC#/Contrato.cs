using System;

class Contrato : Documento, IImprimivel
{
    public Contrato(string titulo) : base(titulo)
    {
    }

    public override void Processar()
    {
        Console.WriteLine("Processando contrato...");
    }

    public void Imprimir()
    {
        Console.WriteLine("Imprimindo contrato...");
    }
}
