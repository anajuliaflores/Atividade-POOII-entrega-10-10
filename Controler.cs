using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using static WpfApp1.Model;

namespace WpfApp1
{
    internal class Controler
    {
        

public class AmigoController
    {
        private List<Amigo> listaAmigos = new List<Amigo>();

        // Cadastrar
        public void Cadastrar(Amigo amigo)
        {
            listaAmigos.Add(amigo);
        }

        // Buscar por apelido
        public Amigo Buscar(string apelido)
        {
            return listaAmigos.FirstOrDefault(a => a.Apelido == apelido);
        }

        // Remover por apelido
        public bool Remover(string apelido)
        {
            var amigo = Buscar(apelido);
            if (amigo != null)
            {
                listaAmigos.Remove(amigo);
                return true;
            }
            return false;
        }

        // Listar todos
        public List<Amigo> ListarTodos()
        {
            return listaAmigos;
        }
    }

}
}
