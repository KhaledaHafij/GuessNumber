using System;
using Microsoft.Maui.Controls;

namespace GuessNumber
{
    public partial class MainPage : ContentPage
    {
        private int targetNumber;
        private int attemptsCount;

        public MainPage()
        {
            InitializeComponent();
            StartNewGame(); 
        }

        private void StartNewGame()
        {
            Random random = new Random();
            targetNumber = random.Next(1, 101);
            attemptsCount = 0;

            UserGuessEntry.Text = string.Empty;
            ResultLabel.Text = "Good luck! Start guessing.";
            ResultLabel.TextColor = Colors.DarkCyan;
            AttemptsLabel.Text = "Total Attempts: 0";
        }

        private void OnGuessButtonClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserGuessEntry.Text))
            {
                ResultLabel.Text = "Please enter a number first.";
                ResultLabel.TextColor = Colors.Red;
                return;
            }

            if (int.TryParse(UserGuessEntry.Text, out int userGuess))
            {
                attemptsCount++;
                AttemptsLabel.Text = $"Total Attempts: {attemptsCount}";

                if (userGuess < targetNumber)
                {
                    ResultLabel.Text = "Too Low! Try a higher number.";
                    ResultLabel.TextColor = Colors.Orange;
                }
                else if (userGuess > targetNumber)
                {
                    ResultLabel.Text = "Too High! Try a lower number.";
                    ResultLabel.TextColor = Colors.Orange;
                }
                else
                {
                    ResultLabel.Text = $"🎉 Correct! The number was {targetNumber}.";
                    ResultLabel.TextColor = Colors.Green;
                    DisplayAlert("Congratulations!", $"You guessed it right in {attemptsCount} attempts!", "OK");
                }
            }
            else
            {
                ResultLabel.Text = "Please enter a valid number.";
                ResultLabel.TextColor = Colors.Red;
            }

            UserGuessEntry.Text = string.Empty;
        }

        private void OnResetButtonClicked(object sender, EventArgs e)
        {
            StartNewGame();
        }
    }
}