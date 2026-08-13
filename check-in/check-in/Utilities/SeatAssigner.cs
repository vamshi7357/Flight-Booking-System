namespace check_in.Utilities
{
    public static class SeatAssigner
    {
        private static readonly char[] Letters = { 'A', 'B', 'C', 'D', 'E', 'F' };
        private static readonly Random _random = new();

        public static string GenerateSeat()
        {
            int row = _random.Next(1, 31);
            char letter = Letters[_random.Next(Letters.Length)];
            return $"{row}{letter}";
        }

        public static List<string> AssignSeats(int count)
        {
            var assigned = new HashSet<string>();
            while (assigned.Count < count)
                assigned.Add(GenerateSeat());
            return assigned.ToList();
        }
    }
}
