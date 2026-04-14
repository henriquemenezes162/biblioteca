using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZstdSharp.Unsafe;

namespace biblioteca
{
    public partial class cadastro : Form
    {
        public cadastro(livro l =null)
        {
            InitializeComponent();
            livroeditando = l;
            if (livroeditando != null)
            {
                txttitulo.Text = l.titulo;
                txtautor.Text = l.autor;
                txtano.Text=l.ano.ToString();
                txtgenero.Text = l.genero;

            }

        }

        private void btnsalvar_Click(object sender, EventArgs e)
        {
            livrocrud crud = new livrocrud();
            livro l = new livro();
            l.titulo = txttitulo.Text;
            l.autor = txtautor.Text;
            l.ano = Convert.ToInt32(txtano.Text);
            l.genero = txtgenero.Text;
            if (livroeditando == null)
            {
                crud.inserir(l);


            }
            else
            {
                l.id = livroeditando.id;
                crud.atualizar(l);

            }
            MessageBox.Show("Salvo com sucesso!");
            this.Close();



        }
        livro livroeditando;
        private void cadastro_Load(object sender, EventArgs e)
        {
            
           
        }
    }
}
