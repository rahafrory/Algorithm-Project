using System;
using System.Text.RegularExpressions;

namespace PassShield
{
    public class PasswordAnalyzer
    {
        // 1. Validate Password
        public bool ValidatePassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password);
        }

        // 2. Check Length
        public bool CheckLength(string password)
        {
            return password != null && password.Length >= 8;
        }

        // 3. Check Uppercase
        public bool ContainsUppercase(string password)
        {
            return password != null && Regex.IsMatch(password, @"[A-Z]");
        }

        // 4. Check Lowercase
        public bool ContainsLowercase(string password)
        {
            return password != null && Regex.IsMatch(password, @"[a-z]");
        }

        // 5. Check Number
        public bool ContainsNumber(string password)
        {
            return password != null && Regex.IsMatch(password, @"\d");
        }

        // 6. Check Special Character
        public bool ContainSpecialCharacter(string password)
        {
            return password != null &&
                   Regex.IsMatch(password, @"[!@#$%^&*()]");
        }

        // 7. Calculate Score
        public int CalculateScore(string password)
        {
            if (!ValidatePassword(password))
                return 0;

            int score = 0;

            if (CheckLength(password))
                score += 20;

            if (ContainsUppercase(password))
                score += 20;

            if (ContainsLowercase(password))
                score += 20;

            if (ContainsNumber(password))
                score += 20;

            if (ContainSpecialCharacter(password))
                score += 20;

            return score;
        }

        // 8. Get Strength Level
        public string GetStrengthLevel(int score)
        {
            if (score <= 40)
                return "Weak";

            else if (score <= 80)
                return "Medium";

            else
                return "Strong";
        }

        // 9. Get Recommendations
        public string GetRecommendations(string password)
        {
            if (!ValidatePassword(password))
                return "Please enter a valid password.";

            string recommendations = "";

            if (!CheckLength(password))
                recommendations += "Use at least 8 characters.\n";

            if (!ContainsUppercase(password))
                recommendations += "Add an uppercase letter.\n";

            if (!ContainsLowercase(password))
                recommendations += "Add a lowercase letter.\n";

            if (!ContainsNumber(password))
                recommendations += "Add a number.\n";

            if (!ContainSpecialCharacter(password))
                recommendations += "Add a special character.\n";

            if (recommendations == "")
                return "Your password meets all basic requirements!";

            return recommendations;
        }
    }
}
