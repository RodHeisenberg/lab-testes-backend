using Xunit;
using CalculadoraApp;

namespace CalculadoraTests;

public class CalculadoraTest
{
    [Fact]
    public void Somar_DoisValores_DeveRetornarVinte()
    {
        // Arrange
        var calc = new Calculadora();
        double a = 15.5, b = 4.5, esperado = 20;

        // Act
        double resultado = calc.Somar(a, b);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void Subtrair_DoisValores_DeveRetornarSete()
    {
        // Arrange
        var calc = new Calculadora();
        double a = 10, b = 3, esperado = 7;

        // Act
        double resultado = calc.Subtrair(a, b);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void Multiplicar_DoisValores_DeveRetornarVinte()
    {
        // Arrange
        var calc = new Calculadora();
        double a = 5, b = 4, esperado = 20;

        // Act
        double resultado = calc.Multiplicar(a, b);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void Dividir_DoisValores_DeveRetornarCinco()
    {
        // Arrange
        var calc = new Calculadora();
        double a = 10, b = 2, esperado = 5;

        // Act
        double resultado = calc.Dividir(a, b);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void Dividir_PorZero_DeveLancarExcecao()
    {
        // Arrange
        var calc = new Calculadora();
        double a = 10, b = 0;

        // Act (preparar a chamada; executada pelo Assert)
        Action acao = () => calc.Dividir(a, b);

        // Assert
        Assert.Throws<DivideByZeroException>(acao);
    }
}
