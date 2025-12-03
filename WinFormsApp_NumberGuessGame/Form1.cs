using System;
using System.Windows.Forms;


namespace NumberGuessingGame
{
    public partial class Form1 : Form
    { // Windows Forms main class inheriting from Form
        private int secretNumber;                // The number to guess
        private int attempts;                    // Number of attempts in current game
        private int? lastGuess = null;           // Stores the last guess to prevent duplicates
        private Random random = new Random();    // Random number generator
        private GameStatistics stats = new GameStatistics(); // Tracks overall statistics

        public Form1()
        { //main method to run the game
            InitializeComponent();
            StartNewGame();
        }

        // Start or restart the game
        private void StartNewGame()
        {
            secretNumber = random.Next(1, 101);  // Generate number between 1 and 100
            attempts = 0;
            lastGuess = null;                     // Reset last guess
            lblFeedback.Text = "";
            lblAttempts.Text = "Current Game Attempts: 0";
            txtGuess.Text = "";
            txtGuess.Focus();

            btnNewGame.Enabled = false; // Disable New Game until current game is finished
            btnSubmit.Enabled = true;   // Ensure Guess button is enabled
        }

        // Handle Guess button click: takes parameter sender and event args
        private void btnSubmit_Click(object sender, EventArgs e){

            if (!int.TryParse(txtGuess.Text, out int guess))
            { // Validate input is an integer and parse it to guess variable 
                lblFeedback.Text = "Please enter a valid number!";
                lblFeedback.ForeColor = Color.Red;
                return;
            }
            // Validate range 1–100
            if (guess < 1 || guess > 100){
                lblFeedback.Text = "Number must be between 1 and 100!";
                lblFeedback.ForeColor = Color.Red;
                return;
            }

            // Check if the guess is the same as the last one
            if (lastGuess.HasValue && guess == lastGuess.Value){ 
                // Determine feedback for repeated guess
                string repeatedFeedback;
                if (guess < secretNumber)
                    repeatedFeedback = $"You already guessed {guess}. It was too low!";
                else if (guess > secretNumber)
                    repeatedFeedback = $"You already guessed {guess}. It was too high!";
                else
                    repeatedFeedback = $"You already guessed {guess}. And it was correct!";
                lblFeedback.Text = repeatedFeedback;
                return;
            }

            attempts++; // Increment attempt count
            lastGuess = guess; // Store current guess
            lblAttempts.Text = $"Attempts: {attempts}";

            if (guess < secretNumber) // If guess is too low
                lblFeedback.Text = $"Too low! You guessed {guess}.";
            else if (guess > secretNumber) // If guess is too high
                lblFeedback.Text = $"Too high! You guessed {guess}.";
            else
            { // Correct guess
                lblFeedback.Text = $"Correct! You guessed in {attempts} attempts.";
                stats.AddGame(attempts); // Add the current game to the overall stats
                UpdateStatistics(); // Update statistics display
                MessageBox.Show($"You guessed it in {attempts} attempts!\n" +
                                $"Total games: {stats.TotalGames}\n" +
                                $"Average attempts: {stats.AverageAttempts:F2}",
                                "Congratulations");

                btnNewGame.Enabled = true;  // Enable New Game button now
                btnSubmit.Enabled = false;  // Disable Guess button until new game
            }
        }


        // Display overall statistics
        private void UpdateStatistics()
        {
            lblTotalGames.Text = $"Total games: {stats.TotalGames}";
            lblAverageAttempts.Text = $"Average attempts: {stats.AverageAttempts:F2}";
        }

        // New Game button click
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            if (btnNewGame.Enabled)
                StartNewGame();
        }
    }
}
