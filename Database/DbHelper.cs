using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

using System.Data;

namespace DistroXDesktop.Database
{
    public static class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            string cs = "Data Source=RINKOWING;Initial Catalog=DistroX_Module2;Integrated Security=True";
            return new SqlConnection(cs);
        }

    }
}
