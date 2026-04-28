// See https://aka.ms/new-console-template for more information
float nota1, nota2, nota3, total;
string nome;
Console.WriteLine("digite o numero A: ");
nota1 = float.Parse(Console.ReadLine());
Console.WriteLine("digite o numero B: ");
nota2 = float.Parse(Console.ReadLine());
Console.WriteLine("digite o numero C: ");
nota3 = float.Parse(Console.ReadLine());

if (nota1 + nota2 >= nota3) ;
{ Console.WriteLine("a soma de A + B e maior ou igual a C");}
if (nota1 + nota3 >= nota2) ;
{ Console.WriteLine("a soma de A + C e maior ou igual a B");}
if (nota2 + nota3 >= nota1) ;
{ Console.WriteLine("a soma de B + C e maior ou igual a A");}