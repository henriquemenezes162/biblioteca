using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace biblioteca
{
    public class conexao
    {
      public static MySqlConnection conectar() 
        {
            return new MySqlConnection(
          "server=localhost;database=biblioteca;uid=root;pwd=;"
        );


        }
            

    }
}
