using System;
using System.Collections.Generic;
using System.Linq;
using TestingSystem.Domain.Entities;
using TestingSystem.Domain.Models;
using TestingSystem.Domain.Repositories;

namespace TestingSystem.ConsoleApp
{
    /// <summary>
    /// Консольний iнтерфейс системи тестування.
    /// </summary>
    internal static class ConsoleUi
    {
        private static readonly QuestionRepository Questions = new QuestionRepository();
        private static readonly TestCatalog Catalog = new TestCatalog(Questions);

        /// <summary>Запускає головне меню.</summary>
        internal static void Run()
        {
            SeedData();

            bool running = true;
            while (running)
            {
                PrintHeader("ГОЛОВНЕ МЕНЮ -- Система тестування");
                Console.WriteLine("  1. Керування питаннями");
                Console.WriteLine("  2. Керування тестами");
                Console.WriteLine("  3. Пройти тест");
                Console.WriteLine("  4. Пошук тестiв");
                Console.WriteLine("  5. Статистика тестiв");
                Console.WriteLine("  0. Вийти");
                Console.Write("\nВибiр: ");

                string choice = Console.ReadLine();
                if (choice != null) choice = choice.Trim();

                switch (choice)
                {
                    case "1": QuestionsMenu(); break;
                    case "2": TestsMenu(); break;
                    case "3": RunTestDemo(); break;
                    case "4": SearchMenu(); break;
                    case "5": StatisticsMenu(); break;
                    case "0": running = false; break;
                    default: Warn("Невiрний вибiр."); break;
                }
            }

            Console.WriteLine("\nДо побачення!");
        }

        // ── Меню питань ──

        private static void QuestionsMenu()
        {
            bool back = false;
            while (!back)
            {
                PrintHeader("КЕРУВАННЯ ПИТАННЯМИ");
                Console.WriteLine("  1. Переглянути всi питання");
                Console.WriteLine("  2. Додати питання + вiдповiдi");
                Console.WriteLine("  3. Змiнити текст питання");
                Console.WriteLine("  4. Видалити питання");
                Console.WriteLine("  5. Переглянути вiдповiдi питання");
                Console.WriteLine("  6. Видалити вiдповiдь");
                Console.WriteLine("  0. Назад");
                Console.Write("\nВибiр: ");

                string choice = Console.ReadLine();
                if (choice != null) choice = choice.Trim();

                switch (choice)
                {
                    case "1": ListAllQuestions(); break;
                    case "2": AddQuestionHardcoded(); break;
                    case "3": EditQuestionText(); break;
                    case "4": DeleteQuestion(); break;
                    case "5": ShowAnswers(); break;
                    case "6": DeleteAnswer(); break;
                    case "0": back = true; break;
                    default: Warn("Невiрний вибiр."); break;
                }
            }
        }

        private static void ListAllQuestions()
        {
            PrintHeader("УСI ПИТАННЯ");
            var list = Questions.GetAll();
            if (list.Count == 0) { Warn("Питань немає."); Pause(); return; }
            foreach (var q in list)
            {
                int correctCount = 0;
                foreach (var a in q.Answers)
                    if (a.IsCorrect) correctCount++;
                Console.WriteLine(string.Format("  {0}  [{1} вiдп., правильних: {2}]",
                    q, q.Answers.Count, correctCount));
            }
            Pause();
        }

        private static void AddQuestionHardcoded()
        {
            // Хардкод — демонстрацiя без введення з консолi.
            var q = new Question("Яке ключове слово для спадкування в C#?");
            q.AddAnswer(new Answer("implements"));
            q.AddAnswer(new Answer("extends"));
            q.AddAnswer(new Answer(":", true));
            q.AddAnswer(new Answer("inherits"));
            Questions.Add(q);
            Ok("Додано питання: " + q);
            Pause();
        }

        private static void EditQuestionText()
        {
            ListAllQuestions();
            Console.Write("Введiть ID питання: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) { Warn("Невiрний ID."); return; }
            Console.Write("Новий текст: ");
            string text = Console.ReadLine() ?? string.Empty;
            Ok(Questions.UpdateText(id, text) ? "Текст змiнено." : "Питання не знайдено.");
            Pause();
        }

        private static void DeleteQuestion()
        {
            ListAllQuestions();
            Console.Write("Введiть ID питання: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) { Warn("Невiрний ID."); return; }
            Ok(Questions.Remove(id) ? "Питання видалено." : "Питання не знайдено.");
            Pause();
        }

        private static void ShowAnswers()
        {
            ListAllQuestions();
            Console.Write("Введiть ID питання: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) { Warn("Невiрний ID."); return; }
            var q = Questions.GetById(id);
            if (q == null) { Warn("Питання не знайдено."); Pause(); return; }
            PrintHeader("ВIДПОВIДI: " + q.Text);
            foreach (var a in q.Answers)
                Console.WriteLine(string.Format("  [{0}] {1}", a.Id, a));
            Pause();
        }

        private static void DeleteAnswer()
        {
            ShowAnswers();
            Console.Write("Введiть ID питання: ");
            int qId;
            if (!int.TryParse(Console.ReadLine(), out qId)) return;
            Console.Write("Введiть ID вiдповiдi: ");
            int aId;
            if (!int.TryParse(Console.ReadLine(), out aId)) return;
            var q = Questions.GetById(qId);
            bool removed = q != null && q.RemoveAnswer(aId);
            Ok(removed ? "Вiдповiдь видалено." : "Не знайдено.");
            Pause();
        }

        // ── Меню тестiв ──

        private static void TestsMenu()
        {
            bool back = false;
            while (!back)
            {
                PrintHeader("КЕРУВАННЯ ТЕСТАМИ");
                Console.WriteLine("  1. Переглянути всi тести");
                Console.WriteLine("  2. Створити тест (хардкод)");
                Console.WriteLine("  3. Змiнити кiлькiсть питань");
                Console.WriteLine("  4. Змiнити час на питання");
                Console.WriteLine("  5. Видалити тест");
                Console.WriteLine("  0. Назад");
                Console.Write("\nВибiр: ");

                string choice = Console.ReadLine();
                if (choice != null) choice = choice.Trim();

                switch (choice)
                {
                    case "1": ListAllTests(); break;
                    case "2": CreateTestHardcoded(); break;
                    case "3": EditTestQuestionCount(); break;
                    case "4": EditTestTime(); break;
                    case "5": DeleteTest(); break;
                    case "0": back = true; break;
                    default: Warn("Невiрний вибiр."); break;
                }
            }
        }

        private static void ListAllTests()
        {
            PrintHeader("УСI ТЕСТИ");
            var tests = Catalog.GetAllTests();
            if (tests.Count == 0) { Warn("Тестiв немає."); Pause(); return; }
            foreach (var t in tests)
                Console.WriteLine(string.Format("  {0}  [питань: {1}]", t, t.Questions.Count));
            Pause();
        }

        private static void CreateTestHardcoded()
        {
            var test = Catalog.CreateTest("Основи C# -- Додатковий", 3, 45);
            var ids = new List<int>();
            var all = Questions.GetAll();
            for (int i = 0; i < all.Count && i < 3; i++)
                ids.Add(all[i].Id);
            if (ids.Count > 0) Catalog.AddQuestionsToTest(test.Id, ids);
            Ok("Створено тест: " + test);
            Pause();
        }

        private static void EditTestQuestionCount()
        {
            ListAllTests();
            Console.Write("ID тесту: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) return;
            Console.Write("Нова кiлькiсть питань: ");
            int count;
            if (!int.TryParse(Console.ReadLine(), out count)) return;
            var test = Catalog.GetTestById(id);
            if (test == null) { Warn("Тест не знайдено."); Pause(); return; }
            test.UpdateQuestionCount(count);
            Ok("Кiлькiсть питань: " + count + ".");
            Pause();
        }

        private static void EditTestTime()
        {
            ListAllTests();
            Console.Write("ID тесту: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) return;
            Console.Write("Новий час (сек): ");
            int sec;
            if (!int.TryParse(Console.ReadLine(), out sec)) return;
            var test = Catalog.GetTestById(id);
            if (test == null) { Warn("Тест не знайдено."); Pause(); return; }
            test.UpdateTimePerQuestion(sec);
            Ok("Час: " + sec + " сек.");
            Pause();
        }

        private static void DeleteTest()
        {
            ListAllTests();
            Console.Write("ID тесту: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) return;
            Ok(Catalog.RemoveTest(id) ? "Тест видалено." : "Тест не знайдено.");
            Pause();
        }

        // ── Проходження тесту (хардкод) ──

        private static void RunTestDemo()
        {
            PrintHeader("ПРОХОДЖЕННЯ ТЕСТУ -- хардкод-демонстрацiя");

            var tests = Catalog.GetAllTests();
            if (tests.Count == 0) { Warn("Спочатку створiть тест."); Pause(); return; }

            var test = tests[0];
            Console.WriteLine("Тест: " + test);

            List<Question> questions;
            try
            {
                questions = test.GetQuestionsForSession();
            }
            catch (InvalidOperationException ex)
            {
                Warn(ex.Message);
                Pause();
                return;
            }

            // Хардкод: вибираємо першу вiдповiдь для кожного питання.
            var answers = new Dictionary<int, int>();
            Console.WriteLine("\nПитання та вибранi вiдповiдi:");
            foreach (var q in questions)
            {
                Console.WriteLine("\n  " + q);
                foreach (var a in q.Answers)
                    Console.WriteLine("    " + a);

                if (q.Answers.Count > 0)
                {
                    var chosen = q.Answers[0];
                    answers[q.Id] = chosen.Id;
                    Console.WriteLine("  => Вибрано: " + chosen.Text);
                }
            }

            // exitedEarly = false — нормальне завершення (вимога 3.4).
            var result = Catalog.RunTest(test.Id, "Тестовий Студент", answers, false);
            Console.WriteLine("\n" + new string('-', 40));
            Console.WriteLine("РЕЗУЛЬТАТ: " + result);
            Pause();
        }

        // ── Пошук ──

        private static void SearchMenu()
        {
            PrintHeader("ПОШУК ТЕСТIВ (вимога 4.1)");
            Console.Write("Ключове слово (або Enter для всiх): ");
            string kw = Console.ReadLine() ?? string.Empty;
            var res = new List<string>(Catalog.SearchTests(kw));
            if (res.Count == 0) Warn("Нiчого не знайдено.");
            else foreach (var r in res) Console.WriteLine("  " + r);
            Pause();
        }

        // ── Статистика ──

        private static void StatisticsMenu()
        {
            PrintHeader("СТАТИСТИКА ТЕСТIВ (вимога 4.2)");
            Console.Write("Назва тесту: ");
            string title = Console.ReadLine() ?? string.Empty;
            foreach (var line in Catalog.GetTestStatistics(title))
                Console.WriteLine("  " + line);
            Pause();
        }

        // ── Iнiцiалiзацiя даних (хардкод) ──

        private static void SeedData()
        {
            var q1 = new Question("Що таке iнкапсуляцiя в ООП?");
            q1.AddAnswer(new Answer("Механiзм наслiдування класiв"));
            q1.AddAnswer(new Answer("Приховування стану та надання публiчного iнтерфейсу", true));
            q1.AddAnswer(new Answer("Перевантаження методiв"));
            Questions.Add(q1);

            var q2 = new Question("Яке ключове слово позначає абстрактний клас у C#?");
            q2.AddAnswer(new Answer("interface"));
            q2.AddAnswer(new Answer("abstract", true));
            q2.AddAnswer(new Answer("virtual"));
            Questions.Add(q2);

            var q3 = new Question("Що таке полiморфiзм?");
            q3.AddAnswer(new Answer("Здатнiсть рiзних типiв реагувати на одне повiдомлення", true));
            q3.AddAnswer(new Answer("Множинне наслiдування"));
            q3.AddAnswer(new Answer("Тип колекцiї"));
            Questions.Add(q3);

            var q4 = new Question("Чим List<T> вiдрiзняється вiд Array?");
            q4.AddAnswer(new Answer("List<T> має динамiчний розмiр", true));
            q4.AddAnswer(new Answer("Немає рiзницi"));
            Questions.Add(q4);

            var q5 = new Question("Що таке делегат у C#?");
            q5.AddAnswer(new Answer("Тип, що представляє посилання на метод", true));
            q5.AddAnswer(new Answer("Ключове слово для спадкування"));
            Questions.Add(q5);

            // Тест 1 -- усi 5 питань
            var t1 = Catalog.CreateTest("Основи C# -- ООП", 5, 60);
            var ids1 = new List<int>();
            foreach (var q in Questions.GetAll()) ids1.Add(q.Id);
            Catalog.AddQuestionsToTest(t1.Id, ids1);

            // Тест 2 -- першi 3 питання
            var t2 = Catalog.CreateTest("Швидкий тест -- C# базовий", 3, 30);
            var ids2 = new List<int>();
            var all = Questions.GetAll();
            for (int i = 0; i < all.Count && i < 3; i++) ids2.Add(all[i].Id);
            Catalog.AddQuestionsToTest(t2.Id, ids2);
        }

        // ── Утилiти ──

        private static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== " + title + " ===");
            Console.ResetColor();
        }

        private static void Ok(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("OK: " + msg);
            Console.ResetColor();
        }

        private static void Warn(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("!! " + msg);
            Console.ResetColor();
        }

        private static void Pause()
        {
            Console.WriteLine("\nНатиснiть Enter для продовження...");
            Console.ReadLine();
        }
    }
}
