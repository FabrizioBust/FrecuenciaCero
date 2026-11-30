using System.Collections.Generic;

namespace FrecuenciaCero
{
    // Estado propio del capítulo III (terminal activado, diálogos ya vistos). Se reinicia con Nueva partida.
    public static class FunicularState
    {
        private static MissionProgress owner;
        private static bool activated;
        private static readonly HashSet<string> seen = new HashSet<string>();

        private static void Sync()
        {
            MissionProgress session = RetenMission.Session;
            if (owner != session) { owner = session; activated = false; seen.Clear(); }
        }
        public static bool Activated { get { Sync(); return activated; } set { Sync(); activated = value; } }
        public static bool Seen(string key) { Sync(); return seen.Contains(key); }
        public static void MarkSeen(string key) { Sync(); seen.Add(key); }
    }
}
