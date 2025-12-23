using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class XmlAdapter : DatabaseReader
{
    private XmlDatabase xmlDb = new XmlDatabase();

    public void Connect()
    {
        xmlDb.LoadFile();
    }

    public string GetData()
    {
        return xmlDb.ReadXml();
    }

    public void Disconnect()
    {
        xmlDb.CloseFile();
    }
}
