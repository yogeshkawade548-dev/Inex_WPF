using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Inex.Repository
{
    public class DBFactory
    {
        private IDbConnection _dbConnection = null;
        public IDbConnection GetConnection()
        {

            _dbConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["dbConnection"].ConnectionString);
            return _dbConnection;
        }

        public IDbCommand GetCommand()
        {
            return new SqlCommand();
        }

        ~DBFactory()
        {
            CloseConnection();
        }

        public void CloseConnection()
        {
            if (_dbConnection != null && _dbConnection.State == ConnectionState.Open)
            {
                try
                {
                    _dbConnection.Close();
                    _dbConnection.Dispose();
                }
                catch { }
            }
        }
    }
}
