namespace PassShield
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        {
            PasswordAnalyzer analyzer = new PasswordAnalyzer();

            string password = "Hello123";

            int score = analyzer.CalculateScore(password);

            string strength = analyzer.GetStrengthLevel(score);

            string recommendations = analyzer.GetRecommendations(password);

            MessageBox.Show(
                "Password: " + password +
                "\nScore: " + score +
                "\nStrength: " + strength +
                "\nRecommendations:\n" + recommendations
            );
        }
    }
    }
}
