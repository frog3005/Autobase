using System;

namespace TrpoLab
{
    class Driver : Person
    {
        private string licenseNumber;
        private string phone;
        private Car car;

        public Driver(string lastName, string firstName,
            string middleName, string licenseNumber, string phone,
            Car car)
            : base(lastName, firstName, middleName)
        {
            this.licenseNumber = licenseNumber;
            this.phone = phone;
            this.car = car;
        }

        // Возвращает закрепленный за водителем автомобиль
        public Car GetCar()
        {
            return car;
        }

        // Делает отметку о выполнении рейса и состоянии автомобиля
        public Mark MakeMark(Trip trip, CarCondition condition,
            string note = "")
        {
            if (car == null || trip.GetCar() != car)
            {
                Console.WriteLine("Рейс " + trip.GetNumber() +
                    " выполняется не на автомобиле водителя!");
                return null;
            }
            trip.Complete();
            car.SetCondition(condition);
            Mark mark = new Mark(DateTime.Now, true, condition, note);
            trip.SetMark(mark);
            mark.Record();
            return mark;
        }

        // Лаб. 7: сведения о водителе для вывода в консоль
        public string GetInfo()
        {
            return GetFIO() + ", ВУ: " + licenseNumber + ", тел.: " + phone;
        }
    }
}
