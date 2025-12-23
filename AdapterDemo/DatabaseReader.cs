using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface DatabaseReader
{
    void Connect();
    string GetData();
    void Disconnect();
}

