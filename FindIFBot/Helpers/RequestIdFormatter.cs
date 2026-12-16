namespace FindIFBot.Helpers
{
    public static class RequestIdFormatter
    {
        /// <summary>
        /// Formats a request id for display: 1234 → 12-34, 12345 → 12-345, 123456 → 123-456.
        /// Shorter ids are shown as-is; longer than 6 digits are unchanged for now.
        /// </summary>
        public static string Format(int requestId)
        {
            var value = requestId.ToString();
            return value.Length switch
            {
                4 => $"{value[..2]}-{value[2..]}",
                5 => $"{value[..2]}-{value[2..]}",
                6 => $"{value[..3]}-{value[3..]}",
                _ => value
            };
        }
    }
}
