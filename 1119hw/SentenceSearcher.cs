using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Homework
{
    internal class SentenceSearcher
    {
        public static void Search(string filePath, string option)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                Console.WriteLine("Error: File does not exist.");
                return;
            }

            string content = File.ReadAllText(filePath);
            List<string> sentences = SplitIntoSentences(content);
            int matchesCount = 0;

            foreach (string rawSentence in sentences)
            {
                string sentence = rawSentence.Trim();
                if (string.IsNullOrEmpty(sentence))
                {
                    continue;
                }

                bool isMatch = false;

                switch (option)
                {
                    case "1":
                        isMatch = HasLowerEnglishLetter(sentence);
                        break;
                    case "2":
                        isMatch = HasDigit(sentence);
                        break;
                    case "3":
                        isMatch = HasUpperEnglishLetter(sentence);
                        break;
                    default:
                        Console.WriteLine("Error: Unknown option.");
                        return;
                }

                if (isMatch)
                {
                    Console.WriteLine($"- {sentence}");
                    matchesCount++;
                }
            }

            Console.WriteLine($"Total matching sentences: {matchesCount}");
        }

        private static List<string> SplitIntoSentences(string text)
        {
            List<string> result = new List<string>();
            StringBuilder current = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                current.Append(ch);

                if (ch == '.' || ch == '!' || ch == '?')
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
            }

            if (current.Length > 0)
            {
                result.Add(current.ToString());
            }

            return result;
        }

        private static bool HasLowerEnglishLetter(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= 'a' && text[i] <= 'z')
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasUpperEnglishLetter(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= 'A' && text[i] <= 'Z')
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasDigit(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsDigit(text[i]))
                {
                    return true;
                }
            }
            return false;
        }
    }
}