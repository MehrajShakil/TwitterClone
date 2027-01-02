using System.Text.RegularExpressions;

namespace TwitterClone.Application.Services
{
    // Finds "@username" in a text. The rules match the username rules in CreateUserDto:
    // 3 to 15 letters, numbers or _. The character before @ can't be part of a word,
    // so "ana@example.com" is not a mention. The frontend uses the same rule in utils/mentions.js.
    public static class MentionParser
    {
        private static readonly Regex Mention =
            new("(?<![a-zA-Z0-9_@.])@([a-zA-Z0-9_]{3,15})(?![a-zA-Z0-9_])", RegexOptions.Compiled);

        // Lowercase and without repeats.
        public static HashSet<string> GetUsernames(string text)
        {
            return Mention.Matches(text).Select(m => m.Groups[1].Value.ToLowerInvariant()).ToHashSet();
        }
    }
}
