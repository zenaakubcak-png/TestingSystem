using System;
using System.Collections.Generic;
using System.Linq;
using TestingSystem.Domain.Common;

namespace TestingSystem.Domain.Models
{
    /// <summary>
    /// Питання тесту.
    /// Узагальнення: Question : BaseEntity (is-a).
    /// Композицiя: Question повнiстю контролює List&lt;Answer&gt; (_answers).
    ///   При видаленнi Question всi Answer видаляються разом з ним.
    /// </summary>
    public class Question : BaseEntity
    {
        private static int _nextId = 1;

        /// <summary>Текст питання.</summary>
        public string Text { get; private set; }

        // Композицiя — Answer не має iншого власника поза цим списком.
        private readonly List<Answer> _answers;

        /// <summary>Список вiдповiдей тiльки для читання (вимога 2.4).</summary>
        public IReadOnlyList<Answer> Answers
        {
            get { return _answers.AsReadOnly(); }
        }

        /// <summary>Iнiцiалiзує нове питання.</summary>
        public Question(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст питання не може бути порожнiм.", "text");

            Id = _nextId++;
            Text = text;
            _answers = new List<Answer>();
        }

        /// <summary>Оновлює текст питання (вимога 1.3).</summary>
        public void UpdateText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст питання не може бути порожнiм.", "text");
            Text = text;
        }

        /// <summary>Додає вiдповiдь — композицiя (вимога 2.1).</summary>
        public void AddAnswer(Answer answer)
        {
            if (answer == null)
                throw new ArgumentNullException("answer");
            _answers.Add(answer);
        }

        /// <summary>Видаляє вiдповiдь за Id (вимога 2.2).</summary>
        public bool RemoveAnswer(int answerId)
        {
            Answer found = null;
            foreach (var a in _answers)
            {
                if (a.Id == answerId)
                {
                    found = a;
                    break;
                }
            }
            if (found == null) return false;
            _answers.Remove(found);
            return true;
        }

        /// <summary>Повертає вiдповiдь за Id.</summary>
        public Answer GetAnswerById(int id)
        {
            foreach (var a in _answers)
                if (a.Id == id) return a;
            return null;
        }

        /// <summary>Перевiряє наявнiсть правильної вiдповiдi (вимога 2.5.1).</summary>
        public bool HasCorrectAnswer()
        {
            foreach (var a in _answers)
                if (a.IsCorrect) return true;
            return false;
        }

        /// <summary>Полiморфний override вiд BaseEntity.</summary>
        public override string ToString()
        {
            return string.Format("[#{0}] {1}", Id, Text);
        }
    }
}
