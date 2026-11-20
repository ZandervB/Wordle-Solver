namespace Wordle_Solver
{
    public partial class WordleSolverForm : Form
    {
        private const string WordListUrl = "https://raw.githubusercontent.com/ZandervB/Wordle-Solver/master/Wordle%20Solver/words.txt";
        private static readonly string WordListPath = Path.Combine(AppContext.BaseDirectory, "words.txt");

        private readonly TextBox[] greenBoxes;
        private readonly TextBox[] yellowBoxes;
        private List<string> wordList = new();
        private string startSuggestion = "";

        public WordleSolverForm()
        {
            InitializeComponent();
            greenBoxes = new[] { green1, green2, green3, green4, green5 };
            yellowBoxes = new[] { yellow1, yellow2, yellow3, yellow4, yellow5 };
            btnFindWords.Enabled = false;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lCount.Text = "Loading word list...";
            try
            {
                wordList = await LoadWordListAsync();
                if (wordList.Count == 0)
                {
                    throw new InvalidDataException("The word list contains no five-letter words.");
                }
                lCount.Text = "";
                startSuggestion = $"Suggested start word: {WordMatcher.SuggestGuess(wordList)?.ToUpperInvariant()}";
                lSuggestion.Text = startSuggestion;
                btnFindWords.Enabled = true;
            }
            catch (Exception ex)
            {
                ShowError($"Could not load the word list: {ex.Message}");
                Close();
            }
        }

        private static async Task<List<string>> LoadWordListAsync()
        {
            string content;
            if (File.Exists(WordListPath))
            {
                content = await File.ReadAllTextAsync(WordListPath);
            }
            else
            {
                using HttpClient httpClient = new();
                content = await httpClient.GetStringAsync(WordListUrl);
                try
                {
                    await File.WriteAllTextAsync(WordListPath, content);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                }
            }

            return content
                .Split('\n')
                .Select(line => line.Trim().ToLowerInvariant())
                .Where(word => word.Length == WordMatcher.WordLength && word.All(char.IsAsciiLetterLower))
                .Distinct()
                .ToList();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (TextBox textBox in greenBoxes.Concat(yellowBoxes).Append(grey))
            {
                textBox.Clear();
            }

            outputText.Clear();
            outputText.Visible = false;
            lCount.Text = "";
            lSuggestion.Text = startSuggestion;
        }

        private void btnFindWords_Click(object sender, EventArgs e)
        {
            if (!TryReadPositions(greenBoxes, "green", out char?[] green)
                || !TryReadPositions(yellowBoxes, "yellow", out char?[] yellow)
                || !TryReadGrey(out string greyLetters))
            {
                HideResults("Fix input");
                return;
            }

            string? conflict = WordMatcher.FindConflict(green, yellow);
            if (conflict != null)
            {
                ShowError(conflict);
                HideResults("Fix conflict");
                return;
            }

            List<string> matches = WordMatcher.FindMatches(wordList, green, yellow, greyLetters);
            outputText.Text = string.Join(Environment.NewLine, matches);
            outputText.Visible = true;
            lCount.Text = $"{matches.Count} possible words found";
            string? nextGuess = WordMatcher.SuggestGuess(matches);
            lSuggestion.Text = nextGuess == null ? "" : $"Suggested next guess: {nextGuess.ToUpperInvariant()}";
        }

        private static bool TryReadPositions(TextBox[] boxes, string colour, out char?[] letters)
        {
            letters = new char?[boxes.Length];
            for (int i = 0; i < boxes.Length; i++)
            {
                string text = boxes[i].Text.Trim();
                if (text.Length == 0)
                {
                    continue;
                }
                if (text.Length != 1 || !char.IsAsciiLetter(text[0]))
                {
                    ShowError($"Invalid input in {colour} box {i + 1}. Enter a single letter or leave it empty.");
                    return false;
                }
                letters[i] = char.ToLowerInvariant(text[0]);
            }
            return true;
        }

        private bool TryReadGrey(out string letters)
        {
            letters = string.Concat(grey.Text.Where(c => !char.IsWhiteSpace(c))).ToLowerInvariant();
            if (!letters.All(char.IsAsciiLetterLower))
            {
                ShowError("Invalid input in the grey box. Enter only letters.");
                return false;
            }
            return true;
        }

        private void HideResults(string status)
        {
            outputText.Visible = false;
            lCount.Text = status;
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
