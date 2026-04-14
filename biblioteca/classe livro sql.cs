using Microsoft.Win32.SafeHandles;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace biblioteca
{
    public class livrocrud
    {
      public void inserir(livro livro) 
        {
            using (MySqlConnection conn = conexao.conectar())
            {
                conn.Open();
                string sql = "INSERT INTO livros (titulo,autor,ano,genero)" +
                      "VALUES (@titulo,@autor,@ano,@genero)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@titulo", livro.titulo);
                cmd.Parameters.AddWithValue("@autor", livro.autor);
                cmd.Parameters.AddWithValue("@ano", livro.ano);
                cmd.Parameters.AddWithValue("@genero", livro.genero);
                cmd.ExecuteNonQuery();

            }
        
        }


        public List<livro> listar()
        {
            List<livro> lista = new List<livro>();
            using (MySqlConnection conn = conexao.conectar())
            {
                conn.Open();
                string sql = "SELECT * FROM livros";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    livro l = new livro();
                    l.id = Convert.ToInt32(dr["id"]);
                    l.titulo = dr["titulo"].ToString();
                    l.autor = dr["autor"].ToString();
                    l.ano = Convert.ToInt32(dr["ano"]);
                    l.genero = dr["genero"].ToString();

                    lista.Add(l);
                }

            }
            return lista;

        }

        public void atualizar(livro livro)
        {
            using (MySqlConnection conn = conexao.conectar())
            {
                conn.Open();
                string sql = "UPDATE livros SET titulo=@titulo, autor=@autor, ano=@ano, genero=@genero WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", livro.id);
                cmd.Parameters.AddWithValue("@titulo", livro.titulo);
                cmd.Parameters.AddWithValue("@autor", livro.autor);
                cmd.Parameters.AddWithValue("@ano", livro.ano);
                cmd.Parameters.AddWithValue("@genero", livro.genero);
                MessageBox.Show("ID que está indo:" + livro.id);
                int linhas = cmd.ExecuteNonQuery();
                MessageBox.Show("Linhas afetadas:" + linhas);

            }




        }

        public void excluir(int id) 
        { 
         using(MySqlConnection conn = conexao.conectar()) 
            {
                conn.Open();
                string sql = "DELETE FROM livros WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand( sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            
            
            
            }
        
        
        
        }










    }
    

}
