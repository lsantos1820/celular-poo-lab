namespace CelularLab.Models;

public abstract class Smartphone
{
    public string Numero { get; private set; }
    public string Modelo { get; protected set; }
    public string Imei { get; protected set; }
    public int Memoria { get; protected set; } // em GB

    protected Smartphone(string numero, string modelo, string imei, int memoria)
    {
        Numero = numero;
        Modelo = modelo;
        Imei = imei;
        Memoria = memoria;
    }

    public void Ligar()
    {
        Console.WriteLine($"📞 Ligando do número {Numero}...");
    }

    public void ReceberLigacao()
    {
        Console.WriteLine($"📲 Recebendo ligação no número {Numero}...");
    }

    // Método abstrato: cada marca vai implementar do seu jeito
    public abstract void InstalarAplicativo(string nomeApp);
}
