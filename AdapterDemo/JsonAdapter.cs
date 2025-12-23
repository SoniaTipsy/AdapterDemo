using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class JsonAdapter : DatabaseReader
{
    private JsonDatabase jsonDb = new JsonDatabase();

    public void Connect()
    {
        jsonDb.OpenJson();
    }

    public string GetData()
    {
        return jsonDb.ReadJson();
    }

    public void Disconnect()
    {
        jsonDb.CloseJson();
    }
}
