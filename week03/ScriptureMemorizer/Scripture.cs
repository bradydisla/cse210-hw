using System;
using System.Collections.Generic;
using System.Linq;

namespace ScriptureMemorizer
{
    public class Scripture
    {
        private Reference _reference;
        private List<Word> _words;

        public Scripture(Reference reference, string text)
        {
            _reference = reference;
            _words = new List<Word>();

            // Split the text by spaces to track each word individually
            string[] splitWords = text.Split(' ');
            foreach (string wordText in splitWords)
            {
                _words.Add(new Word(wordText));
            }
        }

        public void HideRandomWords(int numberToHide)
        {
            Random random = new Random();
            
            // STRETCH CHALLENGE: Filter to select ONLY words that are still visible
            List<Word> visibleWords = _words.Where(w => !w.IsHidden()).ToList();

            // Prevent trying to hide more words than what is left
            int actualToHide = Math.Min(numberToHide, visibleWords.Count);

            for (int i = 0; i < actualToHide; i++)
            {
                int index = random.Next(visibleWords.Count);
                visibleWords[index].Hide();
                visibleWords.RemoveAt(index); // Ensure we don't pick the same word twice in one turn
            }
        }

        public string GetDisplayText()
        {
            List<string> displayedWords = new List<string>();
            foreach (Word word in _words)
            {
                displayedWords.Add(word.GetDisplayText());
            }

            string combinedText = string.Join(" ", displayedWords);
            return $"{_reference.GetDisplayText()} - {combinedText}";
        }

        public bool IsCompletelyHidden()
        {
            return _words.All(w => w.IsHidden());
        }
    }
}