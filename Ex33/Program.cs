// See https://aka.ms/new-console-template for more information
string nome;
float nota1, nota2, nota3, total;
Console.WriteLine("digite o primeiro numero: ");
nota1 = float.Parse(Console.ReadLine());
Console.WriteLine("digite o segundo numero:");
nota2 = float.Parse(Console.ReadLine());
Console.WriteLine("digite o do terceiro numero:");
nota3 = float.Parse(Console.ReadLine());
total = (nota1 + nota2 + nota3) / 10;
Console.WriteLine("A media e: " + total);