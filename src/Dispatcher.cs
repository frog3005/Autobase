using System;
using System.Collections.Generic;

namespace TrpoLab
{
    class Dispatcher : Person
    {
        private int employeeNumber;
        private Autobase autobase;
        private List<Order> orders;
        private List<Trip> trips;

        public Dispatcher(string lastName, string firstName,
            string middleName, int employeeNumber, Autobase autobase)
            : base(lastName, firstName, middleName)
        {
            this.employeeNumber = employeeNumber;
            this.autobase = autobase;
            orders = new List<Order>();
            trips = new List<Trip>();
        }

        // Обрабатывает заявку и создает для нее рейс
        public Trip DistributeOrder(Order order)
        {
            orders.Add(order);
            Trip trip = new Trip(trips.Count + 1, order,
                order.GetDate(), order.GetDate().AddDays(1));
            trips.Add(trip);
            return trip;
        }

        // Назначает на рейс свободный автомобиль, подходящий заявке
        public bool AssignCar(Trip trip)
        {
            foreach (Driver driver in autobase.GetDrivers())
            {
                Car car = driver.GetCar();
                if (car != null && car.Matches(trip.GetOrder()) &&
                    !IsBusy(car))
                {
                    trip.Assign(car);
                    return true;
                }
            }
            Console.WriteLine("Нет подходящего автомобиля для рейса " +
                trip.GetNumber() + "!");
            return false;
        }

        // Проверяет, занят ли автомобиль на другом рейсе
        private bool IsBusy(Car car)
        {
            foreach (Trip trip in trips)
            {
                if (trip.GetCar() == car &&
                    trip.GetStatus() == TripStatus.InProgress)
                {
                    return true;
                }
            }
            return false;
        }

        // Лаб. 7: список созданных диспетчером рейсов
        public List<Trip> GetTrips()
        {
            return trips;
        }

        // Лаб. 7: сведения о диспетчере для вывода в консоль
        public string GetInfo()
        {
            return GetFIO() + ", табельный номер: " + employeeNumber;
        }
    }
}
