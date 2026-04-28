// See https://aka.ms/new-console-template for more information
string nome;
int valor, valorpg, total;
Console.WriteLine("digite o nome da compra:");
valor = int.Parse(Console.ReadLine());
Console.Write("digite o valor do pago:");
valorpg = int.Parse(Console.ReadLine());

total = valorpg - valor;

if (total < 99)
{
    Console.WriteLine("o troco sera com a nota de 100");
}
if (total < 10 && total < 100)
{
    Console.WriteLine("o troco sera com a nota de 10");
}
if (total < 10)
{
    Console.WriteLine("o troco sera com a nota de 1");
}
