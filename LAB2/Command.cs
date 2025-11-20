using System.Collections.Generic;
using System.Windows;

namespace LAB2
{
    public class Command
    {
        public string Type { get; set; }
        public string TargetSquad { get; set; }
        public Point TargetPosition { get; set; }
        public List<Unit> AttackTargets { get; set; }

        public Command(string type, string targetSquad = null, Point? targetPosition = null, List<Unit> attackTargets = null)
        {
            Type = type;
            TargetSquad = targetSquad ?? "all";
            TargetPosition = targetPosition ?? new Point(-1, -1);
            AttackTargets = attackTargets ?? new List<Unit>();
        }
    }
}