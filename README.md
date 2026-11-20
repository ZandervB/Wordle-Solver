# Wordle Solver

This is a C# Windows Forms application that helps solve the Wordle game by finding possible words based on user input. The Wordle game involves guessing a five-letter word within a limited number of attempts.

## Getting Started

To use the Wordle Solver, follow these steps:

1. Clone or download the repository to your local machine.
2. Open the solution in Visual Studio or any C# development environment that supports Windows Forms applications.
3. Build the solution to ensure all dependencies are resolved.
4. Run the application, and the main form of the Wordle Solver will appear.

## Functionality

The main features of the Wordle Solver are as follows:

1. **Asynchronous Initialization**: The application asynchronously loads the word list from a local file named `words.txt`. If the file is not found, it attempts to download it from a specified website.

2. **Word List Download**: If the local `words.txt` file is missing, the application attempts to download it from the URL: `https://raw.githubusercontent.com/ZandervB/Wordle-Solver/master/Wordle%20Solver/words.txt`.

3. **Input and Output Handling**: The user can enter five-letter words with letters placed in different colored positions. The colors represent the confidence level of the letter's position:
   - Green: Correct letter in the correct position.
   - Yellow: Correct letter in an incorrect position.
   - Grey: Incorrect letter that is not part of the target word.

4. **Finding Matching Words**: When the user clicks the "Find Words" button, the Wordle Solver searches for words in the loaded word list that match the input conditions specified by the colored positions.

5. **Conflict Handling**: The application reports a conflict when the same letter is entered as both green and yellow in the same position. A grey letter that is also green or yellow is not a conflict: it means the word contains that letter only as many times as it is marked green or yellow.

6. **Clear Input and Output**: The user can click the "Clear" button to reset the input and output fields.

## Usage

1. **Input Configuration**: Enter the letters of the target word in the respective colored textboxes. Leave a box empty for an unknown letter. Only letters are allowed.

2. **Find Matching Words**: Click the "Find Words" button to find words in the word list that match the input conditions.

3. **Results**: The matching words will be displayed in the output textbox along with the total count of possible words found.

4. **Error Handling**: In case of any errors during initialization, word list download, or conflict detection, appropriate error messages will be displayed.

## Disclaimer

The Wordle Solver relies on the accuracy and completeness of the loaded word list. The success of finding matching words is dependent on the word list being used. The application assumes that the local file `words.txt` or the remote file at the specified URL contains a valid list of words.

## Contributing

Contributions to this project are welcome. If you encounter any issues, have suggestions, or want to enhance the functionality of the Wordle Solver, feel free to submit a pull request or open an issue on the repository.

## License

This project is licensed under the [MIT License](LICENSE). Feel free to use, modify, and distribute it according to the terms of the license.
