using System;
using System.Collections.Generic;

namespace PassShield
{
    // The result the interface (Form1) reads and displays.
    public class ScoreResult
    {
        public int Score { get; set; }
        public string Level { get; set; } = "Weak";
        public bool IsCommonPattern { get; set; }
        public List<string> Recommendations { get; set; } = new List<string>();
    }

    // Member 3: Scoring Algorithm
    // Uses Member 2's PasswordAnalyzer for the character checks,
    // then calculates the final score, strength level and recommendations.
    //
    // Algorithms used in this class:
    //   - Merge Sort       : sorts the common-password dictionary once at startup
    //   - Binary Search    : looks up substrings of the password in that sorted dictionary
    //   - Sliding Window   : detects keyboard / alphabet / number sequences
    //   - Run-length scan  : detects repeated characters
    //   - Insertion Sort   : orders the recommendations by priority
    //   - Multi-selection  : if / else if / else strength classification
    public class PasswordScorer
    {
        private const int PointsPerCriterion = 20;
        private const int CommonPatternPenalty = 40;
        private const int SequenceWindow = 4;
        private const int RepeatLimit = 4;

        private readonly PasswordAnalyzer analyzer = new PasswordAnalyzer();

        // Sorted once (Merge Sort) when the class is first used.
        private static readonly string[] CommonPasswords;
        private static readonly int MinWordLength;
        private static readonly int MaxWordLength;

        private static readonly string[] KeyboardSequences =
        {
            "0123456789", "abcdefghijklmnopqrstuvwxyz",
            "qwertyuiop", "asdfghjkl", "zxcvbnm"
        };

        // A recommendation with a priority (1 = most important).
        private class Tip
        {
            public int Priority;
            public string Text;

            public Tip(int priority, string text)
            {
                Priority = priority;
                Text = text;
            }
        }

        // Static constructor: runs once, prepares the sorted dictionary.
        static PasswordScorer()
        {
            string[] words =
            {
                "password", "123456", "qwerty", "abc123", "111111", "letmein",
                "admin", "welcome", "iloveyou", "monkey", "dragon", "football"
            };

            MergeSort(words, 0, words.Length - 1);
            CommonPasswords = words;

            MinWordLength = words[0].Length;
            MaxWordLength = words[0].Length;
            foreach (string w in words)
            {
                if (w.Length < MinWordLength) MinWordLength = w.Length;
                if (w.Length > MaxWordLength) MaxWordLength = w.Length;
            }
        }

        // ------------------------------------------------------------
        // Main entry point: returns everything the interface needs.
        // ------------------------------------------------------------
        public ScoreResult Evaluate(string? password)
        {
            ScoreResult result = new ScoreResult();
            string pwd = password ?? string.Empty;

            // Step 1: handle empty or invalid input
            if (!analyzer.ValidatePassword(pwd))
            {
                result.Score = 0;
                result.Level = "Weak";
                result.Recommendations.Add("Please enter a password.");
                return result;
            }

            List<Tip> tips = new List<Tip>();

            // Step 2: add 20 points for each criterion that is met
            int score = 0;

            if (analyzer.CheckLength(pwd)) score += PointsPerCriterion;
            else tips.Add(new Tip(2, "Use at least 8 characters."));

            if (analyzer.ContainsUppercase(pwd)) score += PointsPerCriterion;
            else tips.Add(new Tip(3, "Add an uppercase letter (A-Z)."));

            if (analyzer.ContainsLowercase(pwd)) score += PointsPerCriterion;
            else tips.Add(new Tip(4, "Add a lowercase letter (a-z)."));

            if (analyzer.ContainsNumber(pwd)) score += PointsPerCriterion;
            else tips.Add(new Tip(5, "Add a number (0-9)."));

            if (analyzer.ContainSpecialCharacter(pwd)) score += PointsPerCriterion;
            else tips.Add(new Tip(6, "Add a special character such as ! @ # $ %."));

            // Step 3: penalty for common or predictable patterns
            if (IsCommonPattern(pwd))
            {
                result.IsCommonPattern = true;
                score -= CommonPatternPenalty;
                tips.Add(new Tip(1,
                    "Avoid common words, sequences (1234, abcd, qwerty) and repeated characters."));
            }

            // Step 4: keep the score between 0 and 100
            result.Score = Math.Max(0, Math.Min(100, score));

            // Step 5: classify the score
            result.Level = Classify(result.Score);

            // Step 6: sort the recommendations by priority (Insertion Sort)
            InsertionSort(tips);

            foreach (Tip tip in tips)
                result.Recommendations.Add(tip.Text);

            if (result.Recommendations.Count == 0)
                result.Recommendations.Add("Great! Your password meets all the criteria.");

            return result;
        }

        // Multi-selection (if / else if / else) classification
        public string Classify(int score)
        {
            if (score <= 40)
                return "Weak";
            else if (score <= 80)
                return "Medium";
            else
                return "Strong";
        }

        // ------------------------------------------------------------
        // Pattern detection
        // ------------------------------------------------------------
        public bool IsCommonPattern(string password)
        {
            string lower = password.ToLower();

            return ContainsCommonPassword(lower)
                || ContainsSequence(lower)
                || HasRepeatedCharacters(lower);
        }

        // Checks every substring (of a possible dictionary word length)
        // against the sorted dictionary using Binary Search.
        private bool ContainsCommonPassword(string lower)
        {
            for (int start = 0; start < lower.Length; start++)
            {
                for (int len = MinWordLength; len <= MaxWordLength; len++)
                {
                    if (start + len > lower.Length)
                        break;

                    string piece = lower.Substring(start, len);

                    if (BinarySearch(CommonPasswords, piece))
                        return true;
                }
            }

            return false;
        }

        // Sliding window of 4 characters, checked forward and backward
        // against each known sequence.
        private bool ContainsSequence(string lower)
        {
            for (int i = 0; i <= lower.Length - SequenceWindow; i++)
            {
                string chunk = lower.Substring(i, SequenceWindow);
                char[] reversed = chunk.ToCharArray();
                Array.Reverse(reversed);
                string backward = new string(reversed);

                foreach (string sequence in KeyboardSequences)
                {
                    if (sequence.Contains(chunk) || sequence.Contains(backward))
                        return true;
                }
            }

            return false;
        }

        // One pass over the password counting the current run of equal characters.
        private bool HasRepeatedCharacters(string lower)
        {
            int run = 1;

            for (int i = 1; i < lower.Length; i++)
            {
                if (lower[i] == lower[i - 1])
                {
                    run++;
                    if (run >= RepeatLimit)
                        return true;
                }
                else
                {
                    run = 1;
                }
            }

            return false;
        }

        // ------------------------------------------------------------
        // Sorting and searching algorithms
        // ------------------------------------------------------------

        // Merge Sort: O(n log n)
        private static void MergeSort(string[] a, int left, int right)
        {
            if (left >= right)
                return;

            int mid = (left + right) / 2;

            MergeSort(a, left, mid);
            MergeSort(a, mid + 1, right);
            Merge(a, left, mid, right);
        }

        private static void Merge(string[] a, int left, int mid, int right)
        {
            string[] temp = new string[right - left + 1];
            int i = left, j = mid + 1, k = 0;

            while (i <= mid && j <= right)
            {
                if (string.CompareOrdinal(a[i], a[j]) <= 0)
                    temp[k++] = a[i++];
                else
                    temp[k++] = a[j++];
            }

            while (i <= mid) temp[k++] = a[i++];
            while (j <= right) temp[k++] = a[j++];

            for (k = 0; k < temp.Length; k++)
                a[left + k] = temp[k];
        }

        // Binary Search: O(log n), requires a sorted array
        private static bool BinarySearch(string[] sorted, string target)
        {
            int low = 0;
            int high = sorted.Length - 1;

            while (low <= high)
            {
                int mid = (low + high) / 2;
                int cmp = string.CompareOrdinal(sorted[mid], target);

                if (cmp == 0)
                    return true;
                else if (cmp < 0)
                    low = mid + 1;
                else
                    high = mid - 1;
            }

            return false;
        }

        // Insertion Sort: O(m^2) worst case, stable, very fast for tiny lists
        private static void InsertionSort(List<Tip> tips)
        {
            for (int i = 1; i < tips.Count; i++)
            {
                Tip key = tips[i];
                int j = i - 1;

                while (j >= 0 && tips[j].Priority > key.Priority)
                {
                    tips[j + 1] = tips[j];
                    j--;
                }

                tips[j + 1] = key;
            }
        }
    }
}
