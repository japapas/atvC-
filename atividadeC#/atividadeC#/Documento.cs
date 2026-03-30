using System;

abstract class Documento
{
    public string Titulo;

    public Documento(string titulo)
    {
        Titulo = titulo;
    }

    public void ExibirTitulo()
    {
        Console.WriteLine(Titulo);
    }

    public abstract void Processar();
}