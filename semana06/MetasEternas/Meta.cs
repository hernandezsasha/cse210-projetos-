public abstract class Meta
{
    private string _nome;
    private string _descricao;
    private int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public abstract int RegistrarEvento();

    public abstract bool EstaConcluida();

    public virtual string ObterDetalhesEmTexto()
    {
        string caixa = EstaConcluida() ? "[X]" : "[ ]";

        return $"{caixa} {ObterNome()} ({ObterDescricao()})";
    }

    public abstract string ObterRepresentacaoEmTexto();

    protected int ObterPontos()
    {
        return _pontos;
    }

    protected string ObterNome()
    {
        return _nome;
    }

    protected string ObterDescricao()
    {
        return _descricao;
    }
}