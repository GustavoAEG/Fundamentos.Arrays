using System.Numerics;
using Fundamentos.Arrays.DTO;



Produto[] produto = new Produto[]
{
new Produto { Nome = "Blusa", Preco = 20.0 },
new Produto { Nome = "Calça", Preco = 200.0 },
new Produto { Nome = "Cinto", Preco = 20.0 }

};

foreach(var p in produto)
{
    if(p.Preco > 100.0)
    Console.WriteLine(p.Nome + " " + p.Preco);
}

//foreach (double preco in Precos)
//{
//    var DescontoIndividual= preco * 0.10;
//    var PrecoComDesconto = preco - DescontoIndividual;

//    Console.WriteLine("Preco sem desconto" + " " + preco);

//    Console.WriteLine("Preco com desconto" + " " + PrecoComDesconto);

//}
