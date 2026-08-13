string Nome = "Joao Programador";
string email = "joao.pro@gmail.com";
int anoNascimento = 2000;
bool estaDisponivel = true;

int anoAtual= DateTime.Now.Year;
int idade = anoAtual - anoNascimento;
Console.WriteLine("---------------Cartao de Visitas Digital--------------");
Console.WriteLine($"Nome: {Nome}");
Console.WriteLine($"Email: {email}");
Console.WriteLine($"idade: {idade}");
Console.WriteLine($"Status: Disponivel para Projetos!");
Console.WriteLine();
Console.WriteLine("---------------Status atualizado--------------");

estaDisponivel = false;

Console.WriteLine($"Nome: {Nome}");
Console.WriteLine($"Email: {email}");
Console.WriteLine($"idade: {idade}");
Console.WriteLine($"Status: {estaDisponivel}");