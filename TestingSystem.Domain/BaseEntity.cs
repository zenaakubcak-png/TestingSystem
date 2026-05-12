using System;

namespace TestingSystem.Domain.Common
{
    /// <summary>
    /// Абстрактний базовий клас для всiх сутностей.
    /// Узагальнення (is-a): Answer, Question, Test, TestResult наслiдують BaseEntity.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>Унiкальний iдентифiкатор сутностi.</summary>
        public int Id { get; protected set; }

        /// <summary>Полiморфний метод — кожен нащадок надає власну реалiзацiю.</summary>
        public abstract override string ToString();
    }
}
