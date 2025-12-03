# Number Guessing Game: Final Project CS3020 C#

## Description
The Number Guessing Game is a simple, interactive game where the player tries to guess a randomly selected number between **1 and 100** (inclusive).

## How It Works
- The game selects a random number at the start of each round.
- The player inputs their guess.
- The game provides hints:
  - **"Too high"** if the guess is greater than the target number.
  - **"Too low"** if the guess is less than the target number.
- Once the player guesses the correct number, the game ends and displays:
  - The number of attempts it took to guess correctly.
  - Total number of games played.
  - Average number of attempts across all games.

## Features
- Click the **"New Game"** button to start a fresh game without restarting the application.
- Tracks statistics across multiple games.
- Validates input to ensure only numbers between 1 and 100 are accepted.

## How to Run
1. Open the project in your preferred C# IDE (such as **JetBrains Rider** or **Visual Studio**).
2. Ensure `Project.cs` contains the `Main` method to launch the application.
3. Run the project (`Project.cs`) to start the Windows Forms application.
4. Use the form interface to enter guesses and track game statistics.

## Usage Notes
- Input must be numeric and within the specified range. Invalid inputs will prompt an error message.
- Statistics update dynamically as you play multiple games.

