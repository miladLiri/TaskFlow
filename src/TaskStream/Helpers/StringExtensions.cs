namespace TaskStream.Helpers;

public static class StringExtensions
{
    extension(string s)
    {
        public bool DoesNotHaveValue()
            => string.IsNullOrWhiteSpace(s);

        public bool HasValue()
            => !s.DoesNotHaveValue();
    }
}