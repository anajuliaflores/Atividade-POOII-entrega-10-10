using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows;
using System.Collections.Generic;
using static WpfApp1.Model;



namespace UVVkedin
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            var amigo = new Amigo
            {
                Apelido = txtApelido.Text,
                Telefone = txtTelefone.Text,
                Email = txtEmail.Text
            };

            amigos.Add(amigo);

            MessageBox.Show("Amigo cadastrado com sucesso!");
            txtApelido.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
        }

        // Botão Buscar
        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string apelido = txtApelido.Text;
            var encontrado = amigos.Find(a => a.Apelido == apelido);

            if (encontrado != null)
            {
                txtTelefone.Text = encontrado.Telefone;
                txtEmail.Text = encontrado.Email;
                MessageBox.Show("Amigo encontrado!");
            }
            else
            {
                MessageBox.Show("Amigo não encontrado.");
            }
        }

        // Botão Remover
        private void btnRemover_Click(object sender, RoutedEventArgs e)
        {
            string apelido = txtApelido.Text;
            var encontrado = amigos.Find(a => a.Apelido == apelido);

            if (encontrado != null)
            {
                amigos.Remove(encontrado);
                MessageBox.Show("Amigo removido!");
            }
            else
            {
                MessageBox.Show("Amigo não encontrado.");
            }
        }

        // Botão Listar Todos
        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            listBoxAmigos.Items.Clear();

            foreach (var amigo in amigos)
            {
                listBoxAmigos.Items.Add($"{amigo.Apelido} - {amigo.Telefone} - {amigo.Email}");
            }
        }
    }

    // Classe Amigo
    public class Amigo
    {
        public string Apelido { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
    }
}

    
