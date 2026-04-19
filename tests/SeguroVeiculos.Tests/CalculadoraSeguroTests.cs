using SeguroVeiculos.Domain.Services;

namespace SeguroVeiculos.Tests;

[TestClass]
public sealed class CalculadoraSeguroTests
{
    [TestMethod]
    public void Calcular_DeveRetornarValoresEsperados_ParaValorVeiculoDoExemplo()
    {
        var calculadora = new CalculadoraSeguro();

        var calculo = calculadora.Calcular(10_000m);

        Assert.AreEqual(0.025m, calculo.TaxaRisco);
        Assert.AreEqual(250.00m, calculo.PremioRisco);
        Assert.AreEqual(257.50m, calculo.PremioPuro);
        Assert.AreEqual(270.37m, calculo.PremioComercial);
    }

    [TestMethod]
    public void Calcular_DeveRejeitarValorVeiculoInvalido()
    {
        var calculadora = new CalculadoraSeguro();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calculadora.Calcular(0));
    }
}
