using System;

public abstract class Atividade
{
    private DateTime _data;
    private int _duracao;
    
    public Atividade(DateTime data, int duracao)
    {
        _data = data;
        _duracao = duracao;
    }

    public abstract double ObterDistancia();
    public abstract double ObterVelocidade();
    public abstract double ObterRitmo();

    public int ObterDuracao()
    {
        return _duracao;
    }

    public DateTime ObterData()
    {
        return _data;
    }

    public string ObterResumo()
    {
        return $"{ObterData():dd MMM yyyy} ({ObterDuracao()} min) - " + 
               $"Distância: {ObterDistancia():F2} km, " +
               $"Velocidade: {ObterVelocidade():F2} km/h, " +
               $"Ritmo: {ObterRitmo():F2} min/km";
    }
}