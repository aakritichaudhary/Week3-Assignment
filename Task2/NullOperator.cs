using System;

namespace Task2
{
    // Demonstrates several nullable-related operators and patterns in C#.
    internal class NullOperations
    {
        // Returns a displayable name for a possibly-null username
        public string GetDisplayName(string? userName) => userName ?? "<username not provided>";

        // Returns whether the provided name is null or empty using pattern matching
        public bool IsMissing(string? userName) => string.IsNullOrWhiteSpace(userName);

        // Ensures a username and returns the resulting value (uses null-coalescing assignment)
        public string EnsureUserName(ref string? userName)
        {
            userName ??= "Guest";
            return userName!;
        }

        // Demonstrates safe navigation (null-conditional) and a fallback
        public int GetNameLength(string? userName) => userName?.Length ?? 0;
    }
}