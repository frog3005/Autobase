using System.Collections.Generic;

namespace TrpoLab
{
    class Autobase
    {
        private string name;
        private string address;
        private List<Dispatcher> dispatchers;
        private List<Driver> drivers;
        private List<Car> cars;

        public Autobase(string name, string address)
        {
            this.name = name;
            this.address = address;
            dispatchers = new List<Dispatcher>();
            drivers = new List<Driver>();
            cars = new List<Car>();
        }

        public void AddDriver(Driver driver)
        {
            drivers.Add(driver);
        }

        public void AddCar(Car car)
        {
            cars.Add(car);
        }

        public void AddDispatcher(Dispatcher dispatcher)
        {
            dispatchers.Add(dispatcher);
        }

        public List<Driver> GetDrivers()
        {
            return drivers;
        }

        // Лаб. 7: список автомобилей автобазы
        public List<Car> GetCars()
        {
            return cars;
        }

        // Лаб. 7: название и адрес автобазы
        public string GetInfo()
        {
            return name + ", " + address;
        }
    }
}
