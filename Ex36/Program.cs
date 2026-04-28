// See https://aka.ms/new-console-template for more information
string nome;
float v1;
Console.WriteLine("digite seu nome: ");
nome = Console.ReadLine();
Console.WriteLine("digite o valor da venda: ");
v1 = float.Parse(Console.ReadLine());

if (v1 >= 50.000)
{
    Console.WriteLine(nome + "a sua comissao e de: 12% do valor vendido que foi: " + v1);
}
if (v1 >= 30.000 && v1 <= 50.000)
{
    Console.WriteLine(nome + "a sau comissao e de: 9.5 do valor vendido que foi: " + v1);
}
if (v1 <= 30.000)
{
    Console.WriteLine(nome + "a sua comissao e de: 7% do valor vendido que foi: " + v1);
}