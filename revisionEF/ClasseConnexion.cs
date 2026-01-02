using MySql.Data.EntityFramework;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace revisionEF
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class ClasseConnexion:DbContext
    {
        public ClasseConnexion(): base("connbdtest1") { }

        public DbSet<Personne> Personne { get; set; }

    }
}
