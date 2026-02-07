namespace FuzzyMatch.helper
{
    public record helperHashSet
    {
        public static readonly HashSet<string> PREFIXES = new HashSet<string>(
            new[]
            {
                "mr", "mister", "mr.",
                "shri", "shree", "shriman", "sri", "sir",
                "ms", "ms.", "miss",
                "mrs", "mrs.", "smt", "shrimati",
                "km", "kumari", "madam",
                "dr", "dr.", "doctor",
                "prof", "prof.", "professor",
                "mx",
                "self", "individual", "client", "customer",
                "ca", "cs", "adv", "advocate",
                "er", "eng",
                "pandit", "swami", "baba", "guru",
                "maulana", "hafiz", "bhai",
                "singh", "kaur"
            }, StringComparer.OrdinalIgnoreCase
        );

        public static readonly HashSet<string> RELATION = new HashSet<string>(
            new[]
            {
                "s/o", "so", "son of",
                "d/o", "do", "daughter of",
                "w/o", "wo", "wife of",
                "h/o", "ho", "husband of",
                "c/o", "co", "care of",
                "f/o", "fo", "father of",
                "m/o", "mo", "mother of",
                "g/o", "guardian of",
                "nominee of",
                "legal heir of", "lh of",
                "rep by", "represented by",
                "minor", "minor rep by",
                "through", "by",
                "ward of", "adopted by",
                "successor of"
            },
            StringComparer.OrdinalIgnoreCase
        );

        public static readonly HashSet<string> SUFFIXES = new HashSet<string>(
            new[]
            {
                "jr", "sr"
            },
            StringComparer.OrdinalIgnoreCase
        );

        public static readonly HashSet<string> REMOVE_LETTER = new HashSet<string>(
            new[]
            {
                "bhai", "bai", "bhen", "behen", "ben"
            },
                StringComparer.OrdinalIgnoreCase
         );
    }
}
