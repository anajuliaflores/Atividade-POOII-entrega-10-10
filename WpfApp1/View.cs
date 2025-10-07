using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WpfApp1.Controler;
using static WpfApp1.Model;

namespace WpfApp1
{
    internal class View
    {
class Program
    {
        static void Main(string[] args)
        {
            AmigoController controller = new AmigoController();

            controller.Cadastrar(new Amigo("Ana", "9999-1111", "ana@email.com"));
            controller.Cadastrar(new Amigo("João", "8888-2222", "joao@email.com"));

            Console.WriteLine("=== Lista de Amigos ===");
            foreach (var amigo in controller.ListarTodos())
            {
                Console.WriteLine(amigo);
            }

            Console.WriteLine("\nBuscando João:");
            var busca = controller.Buscar("João");
            Console.WriteLine(busca != null ? busca.ToString() : "Não encontrado");

            Console.WriteLine("\nRemovendo João...");
            controller.Remover("João");

            Console.WriteLine("\nLista atualizada:");
            foreach (var amigo in controller.ListarTodos())
            {
                Console.WriteLine(amigo);
            }
        }
    }

}
}
