using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Obligatorisk_Opgave.Logging;

public class MyLogger
{
    private static MyLogger? _instance;

    public static MyLogger Instance
    {
        get
        {
            if (_instance == null)
                _instance = new MyLogger();

            return _instance;
        }
    }

    private MyLogger()
    {
    }

    public void AddListener(TraceListener listener)
    {
        Trace.Listeners.Add(listener);
    }

    public void RemoveListener(TraceListener listener)
    {
        Trace.Listeners.Remove(listener);
    }

    public void Log(string message)
    {
        Trace.WriteLine(message);
    }
}
