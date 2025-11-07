using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB2
{
    // Глава клану (Singleton)
    public sealed class ClanLeader
    {
        private static ClanLeader _instance;
        private static readonly object _lock = new object();

        public Unit LeaderUnit { get; private set; }

        private ClanLeader() { }

        public static ClanLeader Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ClanLeader();
                    }
                    return _instance;
                }
            }
        }

        public void SetLeader(Unit unit)
        {
            LeaderUnit = unit;
        }

        public string GetLeaderInfo()
        {
            if (LeaderUnit == null)
                return "Глава клану не обраний";

            return $"=== ГЛАВА КЛАНУ ===\n" +
                   $"{LeaderUnit.GetInfo()}\n" +
                   $"Спеціальні здібності: Командування військом";
        }
    }
}
