// See https://aka.ms/new-console-template for more information
string nome;
float nota1, nota2, total;
Console.WriteLine("Digite o seu nome: ");
nome = Console.ReadLine();
Console.WriteLine("digite a nota1: ");
nota1 = float.Parse(Console.ReadLine());
Console.WriteLine("digite a nota2: ");
nota2 = float.Parse(Console.ReadLine());
total = nota1 + nota2;

if (total >= 60)
{
    Console.WriteLine("aluno: " + nome + " - aprovado");
}
else
{
    Console.WriteLine("aluno: " + nome + " - reprovado");
}