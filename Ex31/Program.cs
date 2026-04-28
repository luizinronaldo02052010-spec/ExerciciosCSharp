// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
string nome;
float valorA, valorB;
Console.WriteLine("digite o valor de A:");
valorA = float.Parse(Console.ReadLine());
Console.WriteLine("digite o valor de B:");
valorB = float.Parse(Console.ReadLine());

if (valorA >= valorB)
{
    Console.WriteLine("tem o valor maior: " + valorA);
}
else if (valorB >= valorA)
{
    Console.WriteLine("tem o valor maior: " + valorB);
}
