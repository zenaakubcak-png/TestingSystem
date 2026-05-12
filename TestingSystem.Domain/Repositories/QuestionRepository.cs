using System;
using System.Collections.Generic;
using TestingSystem.Domain.Models;

namespace TestingSystem.Domain.Repositories
{
    /// <summary>
    /// Репозиторiй питань (вимоги 1.1–1.4).
    /// Залежнiсть: TestCatalog залежить вiд QuestionRepository.
    /// </summary>
    public class QuestionRepository
    {
        private readonly List<Question> _questions = new List<Question>();

        /// <summary>Усi питання (вимога 1.4).</summary>
        public IReadOnlyList<Question> GetAll()
        {
            return _questions.AsReadOnly();
        }

        /// <summary>Питання за Id.</summary>
        public Question GetById(int id)
        {
            foreach (var q in _questions)
                if (q.Id == id) return q;
            return null;
        }

        /// <summary>Додати питання (вимога 1.1).</summary>
        public void Add(Question question)
        {
            if (question == null)
                throw new ArgumentNullException("question");
            _questions.Add(question);
        }

        /// <summary>Видалити питання (вимога 1.2).</summary>
        public bool Remove(int questionId)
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

        /// <summary>Оновити текст питання (вимога 1.3).</summary>
        public bool UpdateText(int questionId, string newText)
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
            found.UpdateText(newText);
            return true;
        }
    }
}