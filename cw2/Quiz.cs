using System;
using System.Collections.Generic;
using System.Text;

namespace cw2
{
    public class Quiz
    {
        public string Title { get; set; }
        public string Category { get; set; }

        public Quiz(string title, string category)
        {
            Title = title;
            Category = category;
        }

        public static void DisplayQuizzes()
        {
            foreach (var quiz in QuizSys.quizzes)
            {
                Console.WriteLine($"{quiz.Title} ({quiz.Category})");
            }
        }

        public static void FilterByCategory()
        {
            Console.Write("Enter category name: ");
            string inputCategory = Console.ReadLine();

            var filteredQuizzes = QuizSys.quizzes
                .Where(q => q.Category.Equals(inputCategory, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (filteredQuizzes.Count == 0)
            {
                Console.WriteLine("No quizzes found for this category.");
                return;
            }

            Console.WriteLine("\nFiltered Quizzes:");
            foreach (var quiz in filteredQuizzes)
            {
                Console.WriteLine($"{quiz.Title} ({quiz.Category})");
            }
        }
    }

}
