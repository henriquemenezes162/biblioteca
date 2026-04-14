using System.Drawing.Text;

namespace biblioteca
{
    public partial class menutelaprincipal : Form
    {
        public menutelaprincipal()
        {
            InitializeComponent();
        }
        livrocrud crud = new livrocrud();
        private void menutelaprincipal_Load(object sender, EventArgs e)
        {

            dgvlivros.DataSource = crud.listar();


        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("deseja realmente sair?", "confirmação",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                Application.Exit();

            }


        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            cadastro f = new cadastro();
            f.ShowDialog();
            dgvlivros.DataSource = crud.listar();
        }

        private void btnexcluir_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvlivros.CurrentRow.Cells["id"].Value);
            crud.excluir(id);
            dgvlivros.DataSource = crud.listar();

        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            livro l = new livro();
            l.id = Convert.ToInt32(dgvlivros.CurrentRow.Cells[0].Value);
            l.titulo = dgvlivros.CurrentRow.Cells[1].Value.ToString();
            l.autor= dgvlivros.CurrentRow.Cells[2].Value.ToString();
            l.ano = Convert.ToInt32(dgvlivros.CurrentRow.Cells[3].Value);
            l.genero= dgvlivros.CurrentRow.Cells[4].Value.ToString();

            cadastro f = new cadastro(l);
            f.ShowDialog();
            dgvlivros.DataSource= crud.listar();


        }
    }
}
