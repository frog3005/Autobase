using System;

namespace TrpoLab
{
    class Trip
    {
        private int number;
        private DateTime departureDate;
        private DateTime returnDate;
        private TripStatus status;
        private Order order;
        private Car car;
        private Mark mark;

        public Trip(int number, Order order, DateTime departureDate,
            DateTime returnDate)
        {
            this.number = number;
            this.order = order;
            this.departureDate = departureDate;
            this.returnDate = returnDate;
            status = TripStatus.Assigned;
            car = null;
            mark = null;
        }

        // Назначает на рейс автомобиль
        public void Assign(Car car)
        {
            this.car = car;
            status = TripStatus.InProgress;
        }

        // Завершает рейс
        public void Complete()
        {
            status = TripStatus.Completed;
        }

        public int GetNumber()
        {
            return number;
        }

        public TripStatus GetStatus()
        {
            return status;
        }

        public Order GetOrder()
        {
            return order;
        }

        public Car GetCar()
        {
            return car;
        }

        public void SetMark(Mark mark)
        {
            this.mark = mark;
        }

        // Лаб. 7: сведения о рейсе для вывода в консоль
        public string GetInfo()
        {
            string carInfo = "автомобиль не назначен";
            if (car != null)
            {
                carInfo = "автомобиль: " + car.GetInfo();
            }
            return "Рейс №" + number + " (" +
                departureDate.ToString("dd.MM.yyyy") + " - " +
                returnDate.ToString("dd.MM.yyyy") + "), статус: " +
                Texts.ToRussian(status) + "\n      Заявка №" +
                order.GetNumber() + ": " + order.GetRequirements() +
                "\n      " + carInfo;
        }
    }
}
