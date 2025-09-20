using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Infrastructure.Data
{
    public class DbContext : IDbContext
    {
        private readonly IDbConnection _dbConnection;

        public DbContext(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public void Dispose()
        {
            if(_dbConnection.State != ConnectionState.Closed)
                _dbConnection.Close();
            _dbConnection.Dispose();    
        }
    }

    public class DbContextReadOnly : DbContext
    {
        public DbContextReadOnly(IDbConnection dbConnection) : base(dbConnection)
        {
        }
    }
}
