using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class SqlAdapter : DatabaseReader
{
    private SqlDatabase sqlDb = new SqlDatabase();

    public void Connect()
    {
        sqlDb.OpenConnection();
    }

    public string GetData()
    {
        return sqlDb.ExecuteQuery();
    }

    public void Disconnect()
    {
        sqlDb.CloseConnection();
    }
}

