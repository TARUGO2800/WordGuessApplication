using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordGuessApplication
{
    public partial class frmGuessWord : Form
    {
        string[] words = { "computer", "science", "keyboard", "monitor", "programming", "developer" };

        Random rand = new Random();
        string secretWord;
        StringBuilder displayWord = new StringBuilder();

        public frmGuessWord()
        {
            InitializeComponent();
            InitializeWord();
        }

        private void InitializeWord()
        {
            secretWord = words[rand.Next(words.Length)];

            displayWord.Clear();

            for (int i = 0; i < secretWord.Length; i++)
            {
                if (i == 0 || i == secretWord.Length - 1)
                    displayWord.Append(secretWord[i]);
                else
                    displayWord.Append('?');
            }

            lblWord.Text = displayWord.ToString();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string guess = txtGuess.Text.Trim().ToLower();

            if (guess == "")
            {
                MessageBox.Show("Please enter a word.");
                return;
            }

            if (guess == secretWord)
            {
                lblWord.Text = secretWord;
                MessageBox.Show("Correct guess!");

                InitializeWord();
                lstWrong.Items.Clear();
            }
            else
            {
                
                if (!lstWrong.Items.Contains(guess))
                    lstWrong.Items.Add(guess);

                MessageBox.Show("Wrong guess! Try again.");
            }

            txtGuess.Clear();
            txtGuess.Focus();
        }

        private void lblWord_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
