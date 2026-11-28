using System;

namespace PassShield
{
    public class PasswordAnalyzerTest
    {
        public void RunTest()
        {
            PasswordAnalyzer analyzer = new PasswordAnalyzer();

            string password = "Hello123!";

            int score = analyzer.CalculateScore(password);

            Console.WriteLine("Password: " + password);
            Console.WriteLine("Score: " + score);
            Console.WriteLine("Strength: " + analyzer.GetStrengthLevel(score));
            Console.WriteLine("Recommendations: " + analyzer.GetRecommendations(password));
        }
    }
}