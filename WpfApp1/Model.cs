using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    internal class Model
    {
        public class Amigo
        {
            public string Apelido { get; set; }
            public string Telefone { get; set; }
            public string Email { get; set; }

            public Amigo(string apelido, string telefone, string email)
            {
                Apelido = apelido;
                Telefone = telefone;
                Email = email;
            }

            public override string ToString()
            {
                return $"Apelido: {Apelido} | Telefone: {Telefone} | Email: {Email}";
            }
        }

    }
}
