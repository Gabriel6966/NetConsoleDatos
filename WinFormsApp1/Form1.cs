using NetConsoleDatos.Repositories;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            //Llamamos a repository para obtener las salas de la base de datos
            RepositorySalas repository = new RepositorySalas();
            //Mostramos las salas antes de cambiar el nombre de una sala con async y await
            List<string> salas = await repository.GetStringsAsync();
            foreach (string sala in salas)
            {
                listBox1.Items.Add(sala);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
