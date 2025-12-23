using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class DataService
{
    private DatabaseReader reader;

    public void SetReader(DatabaseReader rdr)
    {
        reader = rdr;
    }

    public string LoadData()
    {
        reader.Connect();
        string data = reader.GetData();
        reader.Disconnect();
        return data;
    }
}
