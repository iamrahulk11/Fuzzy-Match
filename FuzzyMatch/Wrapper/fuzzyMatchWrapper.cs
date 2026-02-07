using FuzzyMatch.helper;
using FuzzyMatch.Interface;
using FuzzyMatch.Model.Response;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace domain.Wrapper
{
    public class fuzzyMatchScore
    {
        private readonly IConfiguration _config;
        private readonly ICommon _common;

        //penalties
        public static bool apply_gender_penalty = true;
        public static bool apply_first_letter_penalty = true;
        public static bool apply_first_name_penalty = true;
        public static bool apply_middle_name_penalty = true;
        public static bool apply_last_name_penalty = true;
        public static bool apply_vowel_ending_penalty = true;
        public static bool apply_internal_consonant_penalty = true;
        public static bool apply_per_letter_penalty = true;
        public static bool apply_length_penalty = true;

        // Bonuses
        public static bool apply_name_match_search_bonus = true;

        // Normalization
        public static bool EnableNormalization = true;
        public static bool remove_punctuation = true;
        public static bool remove_prefixes = true;
        public static bool remove_relation_names = true;
        public static bool apply_full_name_alias_replacement = true;
        public static bool remove_suffixes = true;
        public static bool remove_letter = true;
        public static bool apply_middle_name_alias_replacement = true;

        // Score weigh
        public static double max_penalty_total = 0;
        public static double max_penalty_ratio = 0;

        public static double gender_penalty = 0;
        public static double first_letter_strong_penalty = 0;
        public static double first_letter_vowel_penalty = 0;
        public static double first_name_penalty = 0;
        public static double middle_name_penalty = 0;
        public static double last_name_penalty_hard = 0;
        public static double last_name_penalty_soft = 0;
        public static double vowel_ending_hard = 0;
        public static double vowel_ending_soft = 0;
        public static double internal_consonant_penalty = 0;
        public static double per_letter_penalty = 0;
        public static double length_penalty = 0;

        public static double max_bonus_total = 0;
        public static double max_bonus_ratio = 0;

        public static double name_match_bonus = 0;
        public static double max_name_match_bonus = 0;

        public fuzzyMatchScore(IConfiguration configuration, ICommon common)
        {
            _config = configuration;
            _common = common;

            //normalization
            remove_punctuation = Convert.ToBoolean(_config["fuzzy_match_configuration:name_normalize_flags:remove_punctuation"]);
            remove_prefixes = Convert.ToBoolean(_config["fuzzy_match_configuration:name_normalize_flags:remove_prefixes"]);
            remove_relation_names = Convert.ToBoolean(_config["fuzzy_match_configuration:name_normalize_flags:remove_relation_names"]);
            apply_full_name_alias_replacement = Convert.ToBoolean(_config["fuzzy_match_configuration:name_normalize_flags:apply_full_name_alias_replacement"]);
            remove_suffixes = Convert.ToBoolean(_config["fuzzy_match_configuration:name_normalize_flags:remove_suffixes"]);
            remove_letter = Convert.ToBoolean(_config["fuzzy_match_configuration:name_normalize_flags:remove_letter"]);
            apply_middle_name_alias_replacement = Convert.ToBoolean(_config["fuzzy_match_configuration:name_normalize_flags:apply_middle_name_alias_replacement"]);

            //penalty
            apply_gender_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_gender_penalty"]);
            apply_first_letter_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_first_letter_penalty"]);
            apply_middle_name_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_middle_name_penalty"]);
            apply_first_name_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_first_name_penalty"]);
            apply_last_name_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_last_name_penalty"]);
            apply_vowel_ending_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_vowel_ending_penalty"]);
            apply_internal_consonant_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_internal_consonant_penalty"]);
            apply_per_letter_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_per_letter_penalty"]);
            apply_length_penalty = Convert.ToBoolean(_config["fuzzy_match_configuration:penalties_flags:apply_length_penalty"]);

            //bonus
            apply_name_match_search_bonus = Convert.ToBoolean(_config["fuzzy_match_configuration:bonus_flags:apply_name_match_search_bonus"]);

            //penalty score
            max_penalty_total = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:max_penalty_total"]);
            max_penalty_ratio = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:max_penalty_ratio"]);

            gender_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:gender_penalty"]);
            first_letter_strong_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:first_letter_strong_penalty"]);
            first_letter_vowel_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:first_letter_vowel_penalty"]);
            first_name_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:first_name_penalty"]);
            middle_name_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:middle_name_penalty"]);
            last_name_penalty_hard = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:last_name_penalty_hard"]);
            last_name_penalty_soft = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:last_name_penalty_soft"]);
            vowel_ending_hard = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:vowel_ending_hard"]);
            vowel_ending_soft = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:vowel_ending_soft"]);
            internal_consonant_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:internal_consonant_penalty"]);
            per_letter_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:per_letter_penalty"]);
            length_penalty = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:length_penalty"]);

            //bonus score
            max_bonus_total = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:max_bonus_total"]);
            max_bonus_ratio = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:max_bonus_ratio"]);
            name_match_bonus = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:name_match_bonus"]);
            max_name_match_bonus = Convert.ToDouble(_config["fuzzy_match_configuration:score_weights:max_name_match_bonus"]);
        }
        public fuzzyMatchResponse fuzzyScore(string request_id, string first_name, string second_name)
        {
            DataTable _dtAliasTable = _common.fetchNormalizedNameAsync();
            fuzzyMatchResponse _fuzzyMatchResponseResult = Compute(first_name, second_name, _dtAliasTable);

            string serializeResultLog = JsonSerializer.Serialize(
                _fuzzyMatchResponseResult.log, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

            int base_score = Convert.ToInt32(_config["fuzzy_match_configuration:base_score_required"]);
            if (_fuzzyMatchResponseResult.final_score >= base_score)
                _fuzzyMatchResponseResult.is_verified = true;

            //saving logs
            _common.saveFuzzyMatchLogAsync(request_id, _fuzzyMatchResponseResult, serializeResultLog);

            return _fuzzyMatchResponseResult;
        }
        private static fuzzyMatchResponse Compute(string first_name, string second_name, DataTable alias_table)
        {
            //fuzzy result 
            fuzzyMatchResponse _fuzzyMatchResponse = new();
            _fuzzyMatchResponse.first_name = first_name;
            _fuzzyMatchResponse.second_name = second_name;

            List<string> logs = new List<string>();
            first_name = first_name.ToLower();
            second_name = second_name.ToLower();

            // Normalize names first
            string _normalizedFirstName = NameNormalizer.NormalizeName(first_name, alias_table);
            string _normalizedSecondName = NameNormalizer.NormalizeName(second_name, alias_table);

            _fuzzyMatchResponse.normalized_first_name = _normalizedFirstName;
            _fuzzyMatchResponse.normalized_second_name = _normalizedSecondName;

            List<fuzzyScoreLog> _listFuzzyScoreLog = new();

            double baseScore = fetchBaseScore(_normalizedFirstName, _normalizedSecondName);
            _listFuzzyScoreLog.Add(new fuzzyScoreLog
            {
                type = "base_score",
                point_applied = baseScore,
                log = ""
            });

            //sort the name and check is it equal or not, if yes, return with full score
            bool _isNameSame = checkSameNames(_normalizedFirstName, _normalizedSecondName);
            if (_isNameSame)
            {
                _fuzzyMatchResponse.log = new List<fuzzyScoreLog>()
                {
                    new fuzzyScoreLog()
                    {
                        type = "final_score",
                        point_applied = 100,
                        log = "same name"
                    }
                };
                return _fuzzyMatchResponse;
            }

            // Apply penalties
            double totalPenalty = 0;
            double totalBonus = 0;

            //penalty
            if (apply_gender_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.GenderPenalty(first_name, second_name); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_first_letter_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.FirstLetterPenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_first_name_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.FirstNamePenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_middle_name_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.MiddleNamePenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_last_name_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.LastNamePenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_vowel_ending_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.VowelEndingPenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_internal_consonant_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.InternalConsonantPenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_per_letter_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.PerLetterPenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }
            if (apply_length_penalty) { fuzzyScoreLog _fuzzyScoreLog = Penalties.LengthPenalty(_normalizedFirstName, _normalizedSecondName); totalPenalty += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }

            //bonus
            if (apply_name_match_search_bonus) { fuzzyScoreLog _fuzzyScoreLog = Bonuses.NameTokenSearchBonus(_normalizedFirstName, _normalizedSecondName); totalBonus += _fuzzyScoreLog.point_applied; if (!string.IsNullOrEmpty(_fuzzyScoreLog.log)) logs.Add(_fuzzyScoreLog.log); _listFuzzyScoreLog.Add(_fuzzyScoreLog); }

            // Weight-control
            double originalTotalPenalty = totalPenalty;
            double maxAllowedPenalty = Math.Min(max_penalty_total, baseScore * max_penalty_ratio);
            totalPenalty = Math.Min(totalPenalty, maxAllowedPenalty);

            double originalTotalBonus = totalBonus;
            double maxAllowedBonus = Math.Min(max_bonus_total, baseScore * max_bonus_ratio);
            totalBonus = Math.Min(totalBonus, maxAllowedBonus);

            // Final score (STRICT CLAMP)
            double rawScore = baseScore + totalBonus - totalPenalty;
            double finalScore = double.Round(Math.Max(0, Math.Min(100, rawScore)),2);

            // Handle logs
            _listFuzzyScoreLog.AddRange(new List<fuzzyScoreLog>
            {
                new fuzzyScoreLog()
                {
                    type = "max_allowed_penalty",
                    point_applied = maxAllowedPenalty,
                    log = $"Max allowed penalty, Minimum from (max penalty total ({max_penalty_total}), " +
                          $"base score * max penalty ratio ({baseScore} * {max_penalty_ratio}))"
                },
                new fuzzyScoreLog()
                {
                    type = "total_penalty",
                    point_applied = totalPenalty,
                    log = $"Total penalty, Minimum from (total penalty {totalPenalty}, max allowed penalty {maxAllowedPenalty}"
                },
                new fuzzyScoreLog()
                {
                    type = "max_allowed_bonus",
                    point_applied = maxAllowedBonus,
                    log = $"Max allowed bonus, Minimum from (max bonus total ({max_bonus_total}), " +
                          $"base score * max bonus ratio ({baseScore} * {max_bonus_ratio}))"
                },
                new fuzzyScoreLog()
                {
                    type = "total_bonus",
                    point_applied = totalBonus,
                    log = $"Total bonus, Minimum from (total bonus ({totalBonus}), max allowed bonus ({maxAllowedBonus})"
                },
                new fuzzyScoreLog()
                {
                    type = "raw_score",
                    point_applied = rawScore,
                    log = $"Raw score = base score ({baseScore}) + total bonus ({totalBonus}) - total penalty ({totalPenalty})"
                },
                new fuzzyScoreLog()
                {
                    type = "final_score",
                    point_applied = finalScore,
                    log = "Final score clamped between 0 and 100"
                }
            });

            _fuzzyMatchResponse.log = _listFuzzyScoreLog;
            _fuzzyMatchResponse.final_score = finalScore;

            return (_fuzzyMatchResponse);
        }
        private static bool checkSameNames(string n1, string n2)
        {
            var t1 = n1.Split(' ', StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x);
            var t2 = n2.Split(' ', StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x);
            return t1.SequenceEqual(t2, StringComparer.OrdinalIgnoreCase);
        }
        private static double fetchBaseScore(string normalized_first_name, string normalized_second_name)
        {
            double baseScore = 0;

            normalized_first_name = normalizeTokenOrder(normalized_first_name);
            normalized_second_name = normalizeTokenOrder(normalized_second_name);

            // Algorithm-based base score
            double lev = Algorithms.ComputeLevenshteinScore(normalized_first_name, normalized_second_name);
            double jw = Algorithms.ComputeJaroWinklerScore(normalized_first_name, normalized_second_name);

            // calculate base score
            baseScore = (lev + jw) / 2;
            return baseScore;
        }
        private static string normalizeTokenOrder(string name)
        {
            return string.Join(" ",
                name.ToLower()
                    .Trim()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .OrderBy(x => x)
            );
        }
        private static class NameNormalizer
        {
            private static string RemovePunctuation(string name)
            {
                name = Regex.Replace(name, @"[^\w\s]", "");
                name = Regex.Replace(name, @"\s+", " ").Trim();
                return name;
            }
            private static string RemovePrefixes(string name)
            {
                string[] parts = name.Split(' ');
                if (parts.Length == 0) return name;

                string firstWord = parts[0].ToLower();
                if (helperHashSet.PREFIXES.Contains(firstWord))
                    return string.Join(" ", parts.Skip(1));

                return name;
            }
            private static string ApplyFullNameAliasReplacement(string name, DataTable aliasTable)
            {
                // Build dictionary once
                var aliasDict = aliasTable.AsEnumerable().Where(r => r.Field<string>("normalize_type") == "full_name").ToDictionary(r => r.Field<string>("normalize_key"), r => r.Field<string>("normalize_value"));

                foreach (KeyValuePair<string, string> row in aliasDict)
                {
                    string alias = row.Key.ToString().ToLowerInvariant();
                    string canonical = row.Value.ToString().ToLowerInvariant();
                    name = Regex.Replace(name, $@"\b{Regex.Escape(alias)}\b", canonical);
                }
                return name;
            }
            private static string RemoveRelationName(string name)
            {
                var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var resultParts = new List<string>();

                // If the part matches any relation, stop adding further parts
                foreach (var part in parts)
                {
                    if (helperHashSet.RELATION.Contains(part))
                        break;

                    resultParts.Add(part);
                }

                return string.Join(" ", resultParts);
            }
            private static string RemoveSuffixes(string name)
            {
                var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int i = 0; i < words.Length; i++)
                {
                    foreach (var suffix in helperHashSet.SUFFIXES)
                    {
                        if (words[i].EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                        {
                            words[i] = words[i].Substring(0, words[i].Length - suffix.Length);
                            break; // stop checking other suffixes
                        }
                    }
                }

                return string.Join(" ", words);
            }
            private static string RemoveLetter(string name)
            {
                var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

                words.RemoveAll(w =>
                    helperHashSet.REMOVE_LETTER.Any(r =>
                        string.Equals(w, r, StringComparison.OrdinalIgnoreCase))
                );

                return string.Join(" ", words);
            }
            private static string ApplyMiddleNameAliasReplacement(string name, DataTable aliasTable)
            {
                if (string.IsNullOrWhiteSpace(name))
                    return name;

                var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (words.Length < 3)
                    return name;

                // Build dictionary once
                var aliasDict = aliasTable.AsEnumerable().Where(r => r.Field<string>("normalize_type") == "middle_name").ToDictionary(r => r.Field<string>("normalize_key"), r => r.Field<string>("normalize_value"));

                bool modified = false;

                for (int i = 1; i < words.Length - 1; i++)
                {
                    if (aliasDict.TryGetValue(words[i], out var newName))
                    {
                        words[i] = newName;
                        modified = true;
                    }
                }

                return modified ? string.Join(" ", words) : name;
            }
            public static string NormalizeName(string name, DataTable aliasTable)
            {
                if (!EnableNormalization || string.IsNullOrWhiteSpace(name))
                    return name?.Trim() ?? "";

                if (remove_relation_names)
                    name = RemoveRelationName(name);

                if (remove_punctuation)
                    name = RemovePunctuation(name);

                if (remove_prefixes)
                    name = RemovePrefixes(name);

                if (apply_full_name_alias_replacement)
                    name = ApplyFullNameAliasReplacement(name, aliasTable);

                if (remove_suffixes)
                    name = RemoveSuffixes(name);

                if (remove_letter)
                    name = RemoveLetter(name);

                if (apply_middle_name_alias_replacement)
                    name = ApplyMiddleNameAliasReplacement(name, aliasTable);

                return name.Trim();
            }
        }
        private static class Algorithms
        {
            public static int ComputeDistance(string normalized_first_name, string normalized_second_name)
            {
                if (string.IsNullOrEmpty(normalized_first_name)) return normalized_second_name.Length;
                if (string.IsNullOrEmpty(normalized_second_name)) return normalized_first_name.Length;

                int n = normalized_first_name.Length;
                int m = normalized_second_name.Length;
                int[,] d = new int[n + 1, m + 1];

                for (int i = 0; i <= n; i++) d[i, 0] = i;
                for (int j = 0; j <= m; j++) d[0, j] = j;

                for (int i = 1; i <= n; i++)
                {
                    for (int j = 1; j <= m; j++)
                    {
                        int cost = (char.ToLowerInvariant(normalized_first_name[i - 1]) == char.ToLowerInvariant(normalized_second_name[j - 1])) ? 0 : 1;
                        d[i, j] = Math.Min(
                            Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                            d[i - 1, j - 1] + cost
                        );
                    }
                }

                return d[n, m];
            }

            public static double ComputeLevenshteinScore(string normalized_first_name, string normalized_second_name)
            {
                int distance = ComputeDistance(normalized_first_name, normalized_second_name);
                int maxLength = Math.Max(normalized_first_name.Length, normalized_second_name.Length);
                if (maxLength == 0) return 100;
                return (1.0 - (double)distance / maxLength) * 100;
            }

            public static double ComputeJaroWinklerScore(string normalized_first_name, string normalized_second_name)
            {
                if (string.Equals(normalized_first_name, normalized_second_name, StringComparison.OrdinalIgnoreCase))
                    return 100.0;

                int len1 = normalized_first_name.Length;
                int len2 = normalized_second_name.Length;
                int matchDistance = Math.Max(len1, len2) / 2 - 1;

                bool[] s1Matches = new bool[len1];
                bool[] s2Matches = new bool[len2];
                int matches = 0;

                for (int i = 0; i < len1; i++)
                {
                    int start = Math.Max(0, i - matchDistance);
                    int end = Math.Min(i + matchDistance + 1, len2);

                    for (int j = start; j < end; j++)
                    {
                        if (s2Matches[j]) continue;
                        if (char.ToLowerInvariant(normalized_first_name[i]) != char.ToLowerInvariant(normalized_second_name[j])) continue;
                        s1Matches[i] = s2Matches[j] = true;
                        matches++;
                        break;
                    }
                }

                if (matches == 0) return 0.0;

                double t = 0;
                int k = 0;
                for (int i = 0; i < len1; i++)
                {
                    if (!s1Matches[i]) continue;
                    while (!s2Matches[k]) k++;
                    if (char.ToLowerInvariant(normalized_first_name[i]) != char.ToLowerInvariant(normalized_second_name[k])) t++;
                    k++;
                }
                t /= 2.0;

                double jaro = (
                    matches / (double)len1 +
                    matches / (double)len2 +
                    (matches - t) / matches
                ) / 3.0;

                // Winkler boost
                int prefix = 0;
                for (int i = 0; i < Math.Min(4, Math.Min(len1, len2)); i++)
                {
                    if (char.ToLowerInvariant(normalized_first_name[i]) == char.ToLowerInvariant(normalized_second_name[i])) prefix++;
                    else break;
                }

                return (jaro + prefix * 0.1 * (1 - jaro)) * 100;
            }
        }
        private static class Penalties
        {
            private static readonly string vowels = "aeiou";

            // Gender penalty
            public static fuzzyScoreLog GenderPenalty(string first_name, string second_name)
            {
                string[] p1 = first_name.Split(' ');
                string[] p2 = second_name.Split(' ');

                string prefix1 = p1.Length > 0 ? p1[0].ToLower() : "";
                string prefix2 = p2.Length > 0 ? p2[0].ToLower() : "";

                var male = new HashSet<string> { "mr", "shri", "sri", "sir" };
                var female = new HashSet<string> { "mrs", "ms", "miss", "madam" };

                bool isMale1 = male.Contains(prefix1);
                bool isFemale1 = female.Contains(prefix1);

                bool isMale2 = male.Contains(prefix2);
                bool isFemale2 = female.Contains(prefix2);

                if ((isMale1 && isFemale2) || (isFemale1 && isMale2))
                {
                    return new fuzzyScoreLog { type = "gender_penalty", point_applied = gender_penalty, log = $"Gender mismatch detected | Name 1 - {first_name} prefix: '{prefix1}', Name 2 - {second_name} prefix: '{prefix2}'." };
                }

                return new fuzzyScoreLog { type = "gender_penalty", point_applied = 0, log = "no penalty" };
            }

            // First letter penalty
            public static fuzzyScoreLog FirstLetterPenalty(string normalized_first_name, string normalized_second_name)
            {
                if (string.IsNullOrEmpty(normalized_first_name) || string.IsNullOrEmpty(normalized_second_name)) return new fuzzyScoreLog { point_applied = 0, log = "" };

                char a = normalized_first_name[0], b = normalized_second_name[0];
                bool aV = vowels.Contains(a);
                bool bV = vowels.Contains(b);

                double penalty = 0;
                string log = "no penalty";

                if (!aV && !bV && a != b) { penalty = first_letter_strong_penalty; log = $"Strong first-letter mismatch detected. '{a}' vs '{b}' (both consonants)."; }
                else if (aV != bV) { penalty = first_letter_vowel_penalty; log = $"First-letter vowel/consonant mismatch detected. '{a}' ({(aV ? "vowel" : "consonant")}) vs '{b}' ({(bV ? "vowel" : "consonant")})."; }

                return new fuzzyScoreLog { type = "first_letter_penalty", point_applied = penalty, log = log };
            }

            // First name penalty
            public static fuzzyScoreLog FirstNamePenalty(string normalized_first_name, string normalized_second_name)
            {
                string f1 = normalized_first_name.Split(' ')[0];
                string f2 = normalized_second_name.Split(' ')[0];

                double sim = Algorithms.ComputeLevenshteinScore(f1, f2);
                if (sim < 60)
                {
                    return new fuzzyScoreLog { type = "first_name_penalty", point_applied = first_name_penalty, log = $"First-name similarity below threshold. '{f1}' vs '{f2}', similarity={sim:0.##}% (threshold=60%)." };
                }

                return new fuzzyScoreLog { type = "first_name_penalty", point_applied = 0, log = "no penalty" };
            }

            // Middle name penalty
            public static fuzzyScoreLog MiddleNamePenalty(string normalized_first_name, string normalized_second_name)
            {
                string[] words1 = normalized_first_name.Split(' ');
                string[] words2 = normalized_second_name.Split(' ');

                // Extract middle names (exclude first and last)
                string[] middle1 = words1.Length > 2 ? words1[1..^1] : Array.Empty<string>();
                string[] middle2 = words2.Length > 2 ? words2[1..^1] : Array.Empty<string>();

                double penalty = 0;
                string log = "no penalty";

                int minLen = Math.Min(middle1.Length, middle2.Length);
                int maxLen = Math.Max(middle1.Length, middle2.Length);

                // Compare corresponding middle names
                for (int i = 0; i < minLen; i++)
                {
                    double sim = Algorithms.ComputeLevenshteinScore(middle1[i], middle2[i]);
                    if (sim < 80) // only penalize if similarity is low
                        penalty += middle_name_penalty * (1 - sim / 100.0);
                }

                // Penalize for extra middle names
                int extraCount = maxLen - minLen;
                penalty += extraCount * (middle_name_penalty / 2); // half penalty per extra name

                if (penalty > 0)
                    log = $"Middle name mismatch ({string.Join(" ", middle1)} vs {string.Join(" ", middle2)})";

                // Cap penalty at the configured max
                penalty = Math.Min(penalty, middle_name_penalty * 2);

                return new fuzzyScoreLog { type = "middle_name_penalty", point_applied = penalty, log = log };
            }

            // Last name penalty
            public static fuzzyScoreLog LastNamePenalty(string normalized_first_name, string normalized_second_name)
            {
                string[] p1 = normalized_first_name.Split(' '), p2 = normalized_second_name.Split(' ');
                if (p1.Length < 2 || p2.Length < 2) return new fuzzyScoreLog { point_applied = 0, log = "" };

                string l1 = p1[^1], l2 = p2[^1];
                double sim = Algorithms.ComputeLevenshteinScore(l1, l2);

                if (sim < 70)
                    return new fuzzyScoreLog { type = "last_name_penalty", point_applied = last_name_penalty_hard, log = $"Hard last-name mismatch detected. '{l1}' vs '{l2}', similarity={sim:0.##}% (threshold=70%)." };
                else if (sim < 85)
                    return new fuzzyScoreLog { type = "last_name_penalty", point_applied = last_name_penalty_soft, log = $"Soft last-name mismatch detected. '{l1}' vs '{l2}', similarity={sim:0.##}% (threshold=85%)." };

                return new fuzzyScoreLog { type = "last_name_penalty", point_applied = 0, log = "no penalty" };
            }

            // Vowel ending penalty
            public static fuzzyScoreLog VowelEndingPenalty(string normalized_first_name, string normalized_second_name)
            {
                string f1 = normalized_first_name.Split(' ')[0];
                string f2 = normalized_second_name.Split(' ')[0];
                if (f1.Length == 0 || f2.Length == 0) return new fuzzyScoreLog { point_applied = 0, log = "" };

                char e1 = f1[^1], e2 = f2[^1];
                bool v1 = vowels.Contains(e1), v2 = vowels.Contains(e2);

                if (v1 && v2 && e1 != e2)
                    return new fuzzyScoreLog { type = "vowel_ending_penalty", point_applied = vowel_ending_hard, log = $"Hard vowel-ending mismatch detected. '{f1}' ends with '{e1}', '{f2}' ends with '{e2}'." };
                else if (v1 != v2)
                    return new fuzzyScoreLog { type = "vowel_ending_penalty", point_applied = vowel_ending_soft, log = $"Soft vowel-ending mismatch detected. '{f1}' ends with {(v1 ? "a vowel" : "a consonant")}, '{f2}' ends with {(v2 ? "a vowel" : "a consonant")}." };

                return new fuzzyScoreLog { type = "vowel_ending_penalty", point_applied = 0, log = "no penalty" };
            }

            // Internal consonant penalty
            public static fuzzyScoreLog InternalConsonantPenalty(string normalized_first_name, string normalized_second_name)
            {
                string f1 = normalized_first_name.Split(' ')[0];
                string f2 = normalized_second_name.Split(' ')[0];
                int minLen = Math.Min(f1.Length, f2.Length);

                for (int i = 1; i < minLen - 1; i++)
                {
                    if (!vowels.Contains(f1[i]) && !vowels.Contains(f2[i]) && f1[i] != f2[i])
                    {
                        return new fuzzyScoreLog { point_applied = internal_consonant_penalty, log = $"Internal consonant mismatch detected at position {i}. '{f1}' vs '{f2}', '{f1[i]}' ≠ '{f2[i]}'." };
                    }
                }

                return new fuzzyScoreLog { type = "internal_consonant_penalty", point_applied = 0, log = "no penalty" };
            }

            // Per-letter penalty
            public static fuzzyScoreLog PerLetterPenalty(string normalized_first_name, string normalized_second_name)
            {
                string f1 = normalized_first_name.Split(' ')[0];
                string f2 = normalized_second_name.Split(' ')[0];
                int minLen = Math.Min(f1.Length, f2.Length);
                double penalty = 0;
                int misMatchCount = 0;

                for (int i = 0; i < minLen; i++)
                {

                    if (f1[i] != f2[i])
                    {
                        penalty += per_letter_penalty;
                        misMatchCount++;
                    }
                }

                return new fuzzyScoreLog { type = "per_letter_penalty", point_applied = penalty, log = penalty > 0 ? $"Per-letter mismatch detected. '{f1}' vs '{f2}', mismatches={misMatchCount}, comparedLength={minLen}." : "no penalty" };
            }

            // Length difference penalty
            public static fuzzyScoreLog LengthPenalty(string normalized_first_name, string normalized_second_name)
            {
                string[] words1 = normalized_first_name.Split(' ');
                string[] words2 = normalized_second_name.Split(' ');

                int maxLength = Math.Max(words1.Length, words2.Length);
                double totalPenalty = 0;
                string log = "no penalty";

                for (int i = 0; i < maxLength; i++)
                {
                    string w1 = i < words1.Length ? words1[i] : "";
                    string w2 = i < words2.Length ? words2[i] : "";

                    int diff = Math.Abs(w1.Length - w2.Length);
                    if (diff > 0)
                    {
                        totalPenalty += diff * length_penalty;
                        log += $"Length mismatch detected. '{w1}' length={w1.Length}, '{w2}' length={w2.Length}, difference={diff}.";
                    }
                }

                return new fuzzyScoreLog { type = "length_penalty", point_applied = totalPenalty, log = log };
            }
        }
        private static class Bonuses
        {
            public static fuzzyScoreLog NameTokenSearchBonus(string normalized_first_name, string normalized_second_name)
            {
                string[] words1 = normalized_first_name.Split(' ');
                string[] words2 = normalized_second_name.Split(' ');

                double bonus = 0;
                List<string> matchedTokens = new();

                foreach (var token in words1)
                {
                    if (normalized_second_name.Contains(token, StringComparison.OrdinalIgnoreCase))
                    {
                        bonus += name_match_bonus;
                        matchedTokens.Add(token);
                    }
                }

                // cap bonus
                bonus = Math.Min(bonus, max_name_match_bonus);

                return new fuzzyScoreLog
                {
                    type = "name_match_search_bonus",
                    point_applied = bonus,
                    log = bonus > 0
                        ? $"Name-token match bonus applied. Matched tokens: [{string.Join(", ", matchedTokens)}], Bonus={bonus}."
                        : "no bonus"
                };
            }
        }
    }
}
