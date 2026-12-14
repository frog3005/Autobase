using System;

namespace TrpoLab
{
    class Order
    {
        private int number;
        private DateTime date;
        private string departurePoint;
        private string destinationPoint;
        private string bodyType;
        private double weight;

        public Order(int number, DateTime date, string departurePoint,
            string destinationPoint, string bodyType, double weight)
        {
            this.number = number;
            this.date = date;
            this.departurePoint = departurePoint;
            this.destinationPoint = destinationPoint;
            this.bodyType = bodyType;
            this.weight = weight;
        }

        // Возвращает требования заявки к автомобилю
        public string GetRequirements()
        {
            return "вес груза: " + weight +
                " кг, маршрут: " + departurePoint + " - " +
                destinationPoint;
        }

        public int GetNumber()
        {
            return number;
        }

        public DateTime GetDate()
        {
            return date;
        }

        public string GetBodyType()
        {
            return bodyType;
        }

        public double GetWeight()
        {
            return weight;
        }

        // Лаб. 7: сведения о заявке для вывода в консоль
        public string GetInfo()
        {
            return "Заявка №" + number + " от " + date.ToString("dd.MM.yyyy") +
                " (" + GetRequirements() + ")";
        }
    }
}
