using System;
using System.Collections.Generic;
using TestingSystem.Domain.Common;
using TestingSystem.Domain.Models;

namespace TestingSystem.Domain.Entities
{
    /// <summary>
    /// Тест — набiр питань з налаштуваннями.
    /// Узагальнення: Test : BaseEntity (is-a).
    /// Агрегацiя: Test зберiгає посилання на Question.
    ///   Питання iснують незалежно в QuestionRepository;
    ///   видалення Test не знищує Question.
    /// </summary>
    public class Test : BaseEntity
    {
        private static int _nextId = 1;

        /// <summary>Назва тесту.</summary>
        public string Title { get; private set; }

        /// <summary>Кiлькiсть питань у тестi (вимога 3.2.1).</summary>
        public int QuestionCount { get; private set; }

        /// <summary>Час на одне питання в секундах (вимога 3.2.2).</summary>
        public int TimePerQuestionSeconds { get; private set; }

        // Агрегацiя: зберiгаємо посилання на iснуючi Question.
        private readonly List<Question> _questions;

        /// <summary>Питання, що входять до тесту (тiльки для читання).</summary>
        public IReadOnlyList<Question> Questions
        {
            get { return _questions.AsReadOnly(); }
        }

        /// <summary>Iнiцiалiзує новий тест.</summary>
        public Test(string title, int questionCount = 10, int timePerQuestionSeconds = 60)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Назва тесту не може бути порожньою.", "title");
            if (questionCount <= 0)
                throw new ArgumentOutOfRangeException("questionCount", "Кiлькiсть питань має бути бiльше 0.");
            if (timePerQuestionSeconds <= 0)
                throw new ArgumentOutOfRangeException("timePerQuestionSeconds", "Час має бути бiльше 0.");

            Id = _nextId++;
            Title = title;
            QuestionCount = questionCount;
            TimePerQuestionSeconds = timePerQuestionSeconds;
            _questions = new List<Question>();
        }

        /// <summary>Оновлює назву тесту.</summary>
        public void UpdateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Назва тесту не може бути порожньою.", "title");
            Title = title;
        }

        /// <summary>Змiнює кiлькiсть питань (вимога 3.2.1).</summary>
        public void UpdateQuestionCount(int count)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException("count", "Кiлькiсть питань має бути бiльше 0.");
            QuestionCount = count;
        }

        /// <summary>Змiнює час на одне питання (вимога 3.2.2).</summary>
        public void UpdateTimePerQuestion(int seconds)
        {
            if (seconds <= 0)
                throw new ArgumentOutOfRangeException("seconds", "Час має бути бiльше 0.");
            TimePerQuestionSeconds = seconds;
        }

        /// <summary>Додає питання до тесту (агрегацiя — посилання).</summary>
        public void AddQuestion(Question question)
        {
            if (question == null)
                throw new ArgumentNullException("question");

            foreach (var q in _questions)
                if (q.Id == question.Id)
                    throw new InvalidOperationException("Питання вже додано до цього тесту.");

            _questions.Add(question);
        }

        /// <summary>Видаляє питання з тесту (не знищує об'єкт — агрегацiя).</summary>
        public bool RemoveQuestion(int questionId)
        {
            Question found = null;
            foreach (var q in _questions)
            {
                if (q.Id == questionId)
                {
                    found = q;
                    break;
                }
            }
            if (found == null) return false;
            _questions.Remove(found);
            return true;
        }

        /// <summary>
        /// Повертає питання для сесiї проходження тесту.
        /// Питання генеруються автоматично (вимога 2.5).
        /// </summary>
        public List<Question> GetQuestionsForSession()
        {
            var valid = new List<Question>();
            foreach (var q in _questions)
                if (q.HasCorrectAnswer()) valid.Add(q);

            if (valid.Count == 0)
                throw new InvalidOperationException("Тест не мiстить питань з правильною вiдповiддю.");

            var result = new List<Question>();
            for (int i = 0; i < valid.Count && i < QuestionCount; i++)
                result.Add(valid[i]);

            return result;
        }

        /// <summary>Полiморфний override вiд BaseEntity.</summary>
        public override string ToString()
        {
            return string.Format("[#{0}] {1} | {2} пит. | {3} сек/пит.",
                Id, Title, QuestionCount, TimePerQuestionSeconds);
        }
    }
}