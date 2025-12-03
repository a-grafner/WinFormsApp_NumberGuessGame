namespace NumberGuessingGame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.TextBox txtGuess;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Label lblTotalGames;
        private System.Windows.Forms.Label lblAverageAttempts;

        private void InitializeComponent()
        {
            this.lblPrompt = new System.Windows.Forms.Label();
            this.txtGuess = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.lblTotalGames = new System.Windows.Forms.Label();
            this.lblAverageAttempts = new System.Windows.Forms.Label();

            // lblPrompt
            this.lblPrompt.AutoSize = true;
            this.lblPrompt.Location = new System.Drawing.Point(30, 30);
            this.lblPrompt.Text = "Enter your guess:";

            // txtGuess
            this.txtGuess.Location = new System.Drawing.Point(150, 27);

            // btnSubmit
            this.btnSubmit.Location = new System.Drawing.Point(270, 25);
            this.btnSubmit.Text = "Guess";
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // lblFeedback
            this.lblFeedback.AutoSize = true;
            this.lblFeedback.Location = new System.Drawing.Point(30, 70);

            // lblAttempts
            this.lblAttempts.AutoSize = true;
            this.lblAttempts.Location = new System.Drawing.Point(30, 100);
            this.lblAttempts.Text = "Current Game Attempts: 0";

            // btnNewGame
            this.btnNewGame.Location = new System.Drawing.Point(270, 65);
            this.btnNewGame.Text = "New Game";
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);

            // lblTotalGames
            this.lblTotalGames.AutoSize = true;
            this.lblTotalGames.Location = new System.Drawing.Point(30, 130);
            this.lblTotalGames.Text = "Total games: 0";

            // lblAverageAttempts
            this.lblAverageAttempts.AutoSize = true;
            this.lblAverageAttempts.Location = new System.Drawing.Point(30, 160);
            this.lblAverageAttempts.Text = "Average attempts: 0";
            this.AcceptButton = this.btnSubmit;

            // Form1
            this.ClientSize = new System.Drawing.Size(380, 200);
            this.Controls.Add(this.lblPrompt);
            this.Controls.Add(this.txtGuess);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.lblFeedback);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.btnNewGame);
            this.Controls.Add(this.lblTotalGames);
            this.Controls.Add(this.lblAverageAttempts);
            this.Text = "Number Guessing Game";
        }
    }
}
