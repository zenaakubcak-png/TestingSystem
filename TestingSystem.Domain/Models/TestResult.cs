using System;
using TestingSystem.Domain.Common;

namespace TestingSystem.Domain.Models
{
    /// <summary>
    /// Результат проходження тесту студентом.
    /// Узагальнення: TestResult : BaseEntity (is-a).
    /// Агрегацiя: TestCatalog зберiгає List&lt;TestResult&gt; незалежно вiд Test.
    /// </summary>
    public class TestResult : BaseEntity
    {
        private static int _nextId = 1;

        /// <summary>Iм'я студента.</summary>
        public string StudentName { get; private set; }

        /// <summary>Назва тесту.</summary>
        public string TestTitle { get; private set; }

        /// <summary>Загальна кiлькiсть питань.</summary>
        public int TotalQuestions { get; private set; }

        /// <summary>Кiлькiсть правильних вiдповiдей.</summary>
        public int CorrectAnswers { get; private set; }

        /// <summary>Вiдсоток правильних вiдповiдей (вимога 3.3).</summary>
        public double ScorePercent
        {
            get
            {
                if (TotalQuestions == 0) return 0;
                return Math.Round(CorrectAnswers * 100.0 / TotalQuestions, 1);
            }
        }

        /// <summary>Дата та час проходження.</summary>.
        public DateTime TakenAt { get; private set; }

        /// <summary>Iнiцiалiзує результат тесту.</summary>
        public TestResult(string studentName, string testTitle, int totalQuestions, int correctAnswers)
        {
            if (string.IsNullOrWhiteSpace(studentName))
                throw new ArgumentException("Iм'я студента не може бути порожнiм.", "studentName");
            if (totalQuestions < 0)
                throw new ArgumentOutOfRangeException("totalQuestions");
            if (correctAnswers < 0 || correctAnswers > totalQuestions)
                throw new ArgumentOutOfRangeException("correctAnswers");

            Id = _nextId++;
            StudentName = studentName;
            TestTitle = testTitle;
            TotalQuestions = totalQuestions;
            CorrectAnswers = correctAnswers;
            TakenAt = DateTime.Now;
        }

        /// <summary>Полiморфний override вiд BaseEntity.</summary>
        public override string ToString()
        {
            return string.Format("{0} | {1} | {2}/{3} ({4}%) | {5}",
                StudentName, TestTitle, CorrectAnswers, TotalQuestions,
                ScorePercent, TakenAt.ToString("dd.MM.yyyy HH:mm"));
        }
    }
}
