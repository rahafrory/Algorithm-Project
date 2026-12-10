using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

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
    public class PasswordScorer
    {
        private const int PointsPerCriterion = 20;
        private const int CommonPatternPenalty = 40;
        private const int SequenceWindow = 4;

        private readonly PasswordAnalyzer analyzer = new PasswordAnalyzer();

        private static readonly string[] CommonPasswords =
        {
            "password", "123456", "qwerty", "abc123", "111111", "letmein",
            "admin", "welcome", "iloveyou", "monkey", "dragon", "football"
        };

        private static readonly string[] KeyboardSequences =
        {
            "0123456789", "abcdefghijklmnopqrstuvwxyz",
            "qwertyuiop", "asdfghjkl", "zxcvbnm"
        };

        // Main entry point: returns everything the interface needs.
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

            // Step 2: add 20 points for each criterion that is met
            int score = 0;

            if (analyzer.CheckLength(pwd)) score += PointsPerCriterion;
            else result.Recommendations.Add("Use at least 8 characters.");

            if (analyzer.ContainsUppercase(pwd)) score += PointsPerCriterion;
            else result.Recommendations.Add("Add an uppercase letter (A-Z).");

            if (analyzer.ContainsLowercase(pwd)) score += PointsPerCriterion;
            else result.Recommendations.Add("Add a lowercase letter (a-z).");

            if (analyzer.ContainsNumber(pwd)) score += PointsPerCriterion;
            else result.Recommendations.Add("Add a number (0-9).");

            if (analyzer.ContainSpecialCharacter(pwd)) score += PointsPerCriterion;
            else result.Recommendations.Add("Add a special character such as ! @ # $ %.");

            // Step 3: penalty for common or predictable patterns
            if (IsCommonPattern(pwd))
            {
                result.IsCommonPattern = true;
                score -= CommonPatternPenalty;
                result.Recommendations.Add(
                    "Avoid common words, sequences (1234, abcd, qwerty) and repeated characters.");
            }

            // Step 4: keep the score between 0 and 100
            result.Score = Math.Max(0, Math.Min(100, score));

            // Step 5: classify the score
            result.Level = Classify(result.Score);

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

        // Detects common passwords, keyboard/alphabet sequences and repeated characters
        public bool IsCommonPattern(string password)
        {
            string lower = password.ToLower();

            // 1. Contains a well-known weak password
            foreach (string common in CommonPasswords)
            {
                if (lower.Contains(common))
                    return true;
            }

            // 2. Contains 4+ consecutive characters from a sequence (forward or backward)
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

            // 3. Same character repeated 4+ times in a row (e.g. "aaaa", "1111")
            if (Regex.IsMatch(lower, @"(.)\1{3}"))
                return true;

            return false;
        }
    }
}
