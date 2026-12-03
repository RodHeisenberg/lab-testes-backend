using CalculadoraApp;
var calc = new Calculadora();
Console.WriteLine("CALCULADORA C# - SENAI");
Console.WriteLine("Soma: " + calc.Somar(15.5, 4.5));
Console.WriteLine("Subtracao: " + calc.Subtrair(10, 3));
Console.WriteLine("Multiplicacao: " + calc.Multiplicar(5, 4));
Console.WriteLine("Divisao: " + calc.Dividir(10, 2));
try { Console.WriteLine(calc.Dividir(10, 0)); }
catch (DivideByZeroException ex) { Console.WriteLine("Erro: " + ex.Message); }
