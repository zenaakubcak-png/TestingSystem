using System;
using TestingSystem.Domain.Common;

namespace TestingSystem.Domain.Models
{
    /// <summary>
    /// Варiант вiдповiдi на питання.
    /// Узагальнення: Answer : BaseEntity (is-a).
    /// Композицiя: Answer не iснує без Question — зберiгається у Question._answers.
    /// </summary>
    public class Answer : BaseEntity
    {
        private static int _nextId = 1;

        /// <summary>Текст вiдповiдi.</summary>
        public string Text { get; private set; }

        /// <summary>Правильна вiдповiдь — позначається «+» (вимога 2.4.1).</summary>
        public bool IsCorrect { get; private set; }

        /// <summary>Iнiцiалiзує нову вiдповiдь.</summary>
        public Answer(string text, bool isCorrect = false)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст вiдповiдi не може бути порожнiм.", "text");

            Id = _nextId++;
            Text = text;
            IsCorrect = isCorrect;
        }

        /// <summary>Оновлює текст вiдповiдi (вимога 2.3).</summary>
        public void UpdateText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст вiдповiдi не може бути порожнiм.", "text");
            Text = text;
        }

        /// <summary>Позначає як правильну або неправильну (вимога 2.4.1).</summary>
        public void MarkAsCorrect(bool value)
        {
            IsCorrect = value;
        }

        /// <summary>Полiморфний override вiд BaseEntity.</summary>
        public override string ToString()
        {
            return string.Format("[{0}] {1}", IsCorrect ? "+" : " ", Text);
        }
    }
}
