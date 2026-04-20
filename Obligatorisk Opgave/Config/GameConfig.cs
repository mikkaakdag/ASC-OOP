using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Obligatorisk_Opgave.Config;

public class GameConfig
{
    public int MaxX { get; private set; }
    public int MaxY { get; private set; }
    public string Difficulty { get; private set; }

    private static GameConfig? _instance;

    public static GameConfig Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GameConfig();

            return _instance;
        }
    }

    private GameConfig()
    {
        LoadConfig();
    }

    private void LoadConfig()
    {
        XElement xml = XElement.Load("GameConfig.xml");

        MaxX = int.Parse(xml.Element("MaxX")!.Value);
        MaxY = int.Parse(xml.Element("MaxY")!.Value);
        Difficulty = xml.Element("Difficulty")!.Value;
    }
}
