namespace payment.Utilities
{
    public static class PnrGenerator
    {
        private static readonly Random _random = new();
        private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public static string Generate(int length = 8)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => Chars[_random.Next(Chars.Length)])
                .ToArray());
        }
    }
}
