using System;
using System.Windows;
using WpfApp1; // importa seu projeto
using static WpfApp1.Model;

namespace UVVkedin
{
    public partial class MainWindow : Window
    {
        // Cria o controller para gerenciar os amigos
        private Controler.AmigoController controller = new Controler.AmigoController();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            var amigo = new Amigo(txtApelido.Text, txtTelefone.Text, txtEmail.Text);
            controller.Cadastrar(amigo);
            MessageBox.Show("Amigo cadastrado com sucesso!");
            LimparCampos();
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            var amigo = controller.Buscar(txtApelido.Text);
            if (amigo != null)
                MessageBox.Show(amigo.ToString(), "Amigo encontrado");
            else
                MessageBox.Show("Amigo não encontrado.");
        }

        private void btnRemover_Click(object sender, RoutedEventArgs e)
        {
            if (controller.Remover(txtApelido.Text))
                MessageBox.Show("Amigo removido!");
            else
                MessageBox.Show("Amigo não encontrado.");
        }

        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            listBoxAmigos.Items.Clear();
            foreach (var amigo in controller.ListarTodos())
            {
                listBoxAmigos.Items.Add(amigo.ToString());
            }
        }

        private void LimparCampos()
        {
            txtApelido.Text = "";
            txtTelefone.Text = "";
            txtEmail.Text = "";
        }
    }
}
