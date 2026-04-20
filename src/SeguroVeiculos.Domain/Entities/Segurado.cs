namespace SeguroVeiculos.Domain.Entities;

public sealed class Segurado
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; } = string.Empty;
    public string Cpf { get; private set; } = string.Empty;
    public int Idade { get; private set; }

    private Segurado()
    {
    }

    public Segurado(string nome, string cpf, int idade)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do segurado e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(cpf))
        {
            throw new ArgumentException("O CPF do segurado e obrigatorio.", nameof(cpf));
        }

        if (idade <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(idade), "A idade deve ser maior que zero.");
        }

        Nome = nome.Trim();
        Cpf = cpf.Trim();
        Idade = idade;
    }

    public static Segurado Rehydrate(Guid id, string nome, string cpf, int idade)
    {
        var segurado = new Segurado(nome, cpf, idade)
        {
            Id = id
        };

        return segurado;
    }
}
