using System;

namespace TrpoLab
{
    class Mark
    {
        private DateTime date;
        private bool tripCompleted;
        private CarCondition condition;
        private string note;

        public Mark(DateTime date, bool tripCompleted,
            CarCondition condition, string note = "")
        {
            this.date = date;
            this.tripCompleted = tripCompleted;
            this.condition = condition;
            this.note = note;
        }

        // Фиксирует отметку: выводит ее в консоль
        public void Record()
        {
            string result;
            if (tripCompleted)
            {
                result = "выполнен";
            }
            else
            {
                result = "не выполнен";
            }
            Console.WriteLine("Отметка от " + date.ToString("dd.MM.yyyy HH:mm") +
                ": рейс " + result + ", состояние автомобиля: " +
                Texts.ToRussian(condition) + ", примечание: " + note);
        }
    }
}
