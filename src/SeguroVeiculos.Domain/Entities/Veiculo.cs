namespace SeguroVeiculos.Domain.Entities;

public sealed class Veiculo
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public decimal Valor { get; private set; }
    public string MarcaModelo { get; private set; } = string.Empty;

    private Veiculo()
    {
    }

    public Veiculo(decimal valor, string marcaModelo)
    {
        if (valor <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(valor), "O valor do veiculo deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(marcaModelo))
        {
            throw new ArgumentException("A marca/modelo do veiculo e obrigatoria.", nameof(marcaModelo));
        }

        Valor = valor;
        MarcaModelo = marcaModelo.Trim();
    }

    public static Veiculo Rehydrate(Guid id, decimal valor, string marcaModelo)
    {
        var veiculo = new Veiculo(valor, marcaModelo)
        {
            Id = id
        };

        return veiculo;
    }
}
