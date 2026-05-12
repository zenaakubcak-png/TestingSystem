using System;
using System.Collections.Generic;
using TestingSystem.Domain.Entities;
using TestingSystem.Domain.Interfaces;
using TestingSystem.Domain.Models;

namespace TestingSystem.Domain.Repositories
{
    /// <summary>
    /// Каталог тестiв (вимоги 3, 4).
    /// Реалiзацiя: TestCatalog реалiзує ISearchable та IStatisticsProvider.
    /// Агрегацiя: мiстить List&lt;Test&gt; та List&lt;TestResult&gt;.
    /// Залежнiсть: отримує QuestionRepository через конструктор.
    /// </summary>
    public class TestCatalog : ISearchable, IStatisticsProvider
    {
        private readonly List<Test> _tests = new List<Test>();
        private readonly List<TestResult> _results = new List<TestResult>();

        // Залежнiсть — TestCatalog залежить вiд QuestionRepository.
        private readonly QuestionRepository _questionRepository;

        /// <summary>Iнiцiалiзує каталог тестiв.</summary>
        public TestCatalog(QuestionRepository questionRepository)
        {
            if (questionRepository == null)
                throw new ArgumentNullException("questionRepository");
            _questionRepository = questionRepository;
        }

        // ── Управлiння тестами (вимоги 3.x) ──

        /// <summary>Усi тести.</summary>
        public IReadOnlyList<Test> GetAllTests()
        {
            return _tests.AsReadOnly();
        }

        /// <summary>Тест за Id.</summary>
        public Test GetTestById(int id)
        {
            foreach (var t in _tests)
                if (t.Id == id) return t;
            return null;
        }

        /// <summary>Створити тест (вимога 3.1).</summary>
        public Test CreateTest(string title, int questionCount, int timePerQuestionSeconds)
        {
            var test = new Test(title, questionCount, timePerQuestionSeconds);
            _tests.Add(test);
            return test;
        }

        /// <summary>Видалити тест.</summary>
        public bool RemoveTest(int testId)
        {
            Test found = null;
            foreach (var t in _tests)
            {
                if (t.Id == testId)
                {
                    found = t;
                    break;
                }
            }
            if (found == null) return false;
            _tests.Remove(found);
            return true;
        }

        /// <summary>
        /// Додає питання до тесту за їхнiми Id.
        /// Демонстрацiя агрегацiї: Test зберiгає посилання на iснуючi Question.
        /// </summary>
        public void AddQuestionsToTest(int testId, IEnumerable<int> questionIds)
        {
            Test test = GetTestById(testId);
            if (test == null)
                throw new KeyNotFoundException("Тест #" + testId + " не знайдено.");

            foreach (var qId in questionIds)
            {
                Question question = _questionRepository.GetById(qId);
                if (question == null)
                    throw new KeyNotFoundException("Питання #" + qId + " не знайдено.");
                test.AddQuestion(question);
            }
        }

        // ── Проходження тесту ──

        /// <summary>
        /// Запускає сесiю тесту та зберiгає результат.
        /// Пiдтримує передчасний вихiд (вимога 3.4) через exitedEarly.
        /// </summary>
        public TestResult RunTest(
            int testId,
            string studentName,
            Dictionary<int, int> answersById,
            bool exitedEarly = false)
        {
            Test test = GetTestById(testId);
            if (test == null)
                throw new KeyNotFoundException("Тест #" + testId + " не знайдено.");

            List<Question> questions = test.GetQuestionsForSession();
            int correct = 0;

            foreach (var question in questions)
            {
                int chosenId;
                if (!answersById.TryGetValue(question.Id, out chosenId)) continue;
                Answer answer = question.GetAnswerById(chosenId);
                if (answer != null && answer.IsCorrect) correct++;
            }

            int total = exitedEarly ? answersById.Count : questions.Count;
            var result = new TestResult(studentName, test.Title, total, correct);
            _results.Add(result);
            return result;
        }

        // ── Реалiзацiя ISearchable (вимога 4.1) ──

        /// <summary>Пошук тестiв за ключовим словом у назвi.</summary>
        public IEnumerable<string> SearchTests(string keyword)
        {
            var result = new List<string>();
            foreach (var t in _tests)
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    t.Title.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(t.ToString());
                }
            }
            return result;
        }

        // ── Реалiзацiя IStatisticsProvider (вимога 4.2) ──

        /// <summary>Статистика результатiв по назвi тесту.</summary>
        public IEnumerable<string> GetTestStatistics(string testTitle)
        {
            var filtered = new List<TestResult>();
            foreach (var r in _results)
                if (string.Equals(r.TestTitle, testTitle, StringComparison.OrdinalIgnoreCase))
                    filtered.Add(r);

            var lines = new List<string>();

            if (filtered.Count == 0)
            {
                lines.Add("Немає результатiв для тесту «" + testTitle + "».");
                return lines;
            }

            double sum = 0;
            foreach (var r in filtered) sum += r.ScorePercent;
            double avg = sum / filtered.Count;

            lines.Add("Тест: " + testTitle);
            lines.Add(string.Format("Спроб: {0} | Середнiй бал: {1:F1}%", filtered.Count, avg));
            lines.Add(new string('-', 40));
            foreach (var r in filtered) lines.Add(r.ToString());

            return lines;
        }
    }
}
