public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _estaConcluida = false;
    }

    public override int RegistrarEvento()
    {
        if (_estaConcluida)
        {
            return 0;
        }

        _estaConcluida = true;
        return ObterPontos();
    }
    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"Simples:{ObterNome()},{ObterDescricao()},{ObterPontos()},{_estaConcluida}";
    }
}