using System;
using System.Collections.Generic;

namespace TrpoLab
{
    // Интерактивное текстовое приложение «Автобаза».
    // Реализует взаимодействие между классами предметной области.
    class AutobaseApp
    {
        private Autobase autobase;
        private Dispatcher dispatcher;
        private List<Order> pendingOrders;   // заявки, ожидающие распределения
        private int nextOrderNumber;

        public AutobaseApp()
        {
            pendingOrders = new List<Order>();
            nextOrderNumber = 1;
            FillTestData();
        }

        // Тип кузова одинаковый для всех автомобилей и заявок (для простоты)
        private const string BodyType = "грузовой";

        // Начальные данные: автобаза, диспетчер, водители и автомобили
        private void FillTestData()
        {
            autobase = new Autobase("Автобаза №1", "г. Минск");
            dispatcher = new Dispatcher("Петров", "Пётр", "Петрович", 1, autobase);
            autobase.AddDispatcher(dispatcher);

            AddDriverWithCar("Иванов", "Иван", "Иванович", "123456", "111-11-11",
                new Car("1111", "ГАЗ", 1000, BodyType));
            AddDriverWithCar("Сидоров", "Сидор", "Сидорович", "234567", "222-22-22",
                new Car("2222", "МАЗ", 5000, BodyType));
            AddDriverWithCar("Смирнов", "Сергей", "Сергеевич", "345678", "333-33-33",
                new Car("3333", "КАМАЗ", 10000, BodyType,
                    CarCondition.UnderRepair));
        }

        private void AddDriverWithCar(string lastName, string firstName,
            string middleName, string license, string phone, Car car)
        {
            autobase.AddCar(car);
            autobase.AddDriver(new Driver(lastName, firstName, middleName,
                license, phone, car));
        }

        // Главный цикл: текстовое меню (см. листинг 7.5)
        public void Run()
        {
            byte selectItem = 255;
            while (selectItem != 0)
            {
                Clear();
                switch (selectItem)
                {
                    case 1: ShowDriversAndCars(); break;
                    case 2: CreateOrder(); break;
                    case 3: ShowOrders(); break;
                    case 4: DistributeOrder(); break;
                    case 5: AssignCarToTrip(); break;
                    case 6: MakeMark(); break;
                    case 7: ShowTrips(); break;
                    case 8: ChangeCarCondition(); break;
                    case 255:
                        break;
                    default:
                        break;
                }
                if (selectItem != 255)
                {
                    ConsoleInput.Pause();
                    Clear();
                }
                selectItem = ReadMenuItem();
                Clear();
            }
            Console.WriteLine("Работа программы завершена.");
        }

        private void Clear()
        {
            try { Console.Clear(); }
            catch (System.IO.IOException) { /* вывод перенаправлен */ }
        }

        private void PrintHeader()
        {
            Console.WriteLine("Приложение для управления автобазой");
            Console.WriteLine(autobase.GetInfo());
            Console.WriteLine("Диспетчер: " + dispatcher.GetInfo());
            Console.WriteLine();
        }

        // Выводит меню и считывает выбранный пункт
        private byte ReadMenuItem()
        {
            PrintHeader();
            Console.WriteLine("Выберите действие для совершения операции:");
            Console.WriteLine("1 - Показать водителей и автомобили");
            Console.WriteLine("2 - Создать заявку");
            Console.WriteLine("3 - Показать заявки");
            Console.WriteLine("4 - Распределить заявку (создать рейс)");
            Console.WriteLine("5 - Назначить автомобиль на рейс");
            Console.WriteLine("6 - Отметить выполнение рейса (водитель)");
            Console.WriteLine("7 - Показать рейсы");
            Console.WriteLine("8 - Изменить состояние автомобиля");
            Console.WriteLine("0 - Выход");
            return (byte)ConsoleInput.ReadInt("> ", 0, 8);
        }

        // 1. Водители и закрепленные за ними автомобили
        private void ShowDriversAndCars()
        {
            PrintHeader();
            Console.WriteLine("Водители и закрепленные автомобили:");
            int i = 1;
            foreach (Driver driver in autobase.GetDrivers())
            {
                Console.WriteLine(i + ". " + driver.GetInfo());
                Console.WriteLine("   Автомобиль: " + driver.GetCar().GetInfo());
                i++;
            }
        }

        // 2. Ввод новой заявки
        private void CreateOrder()
        {
            PrintHeader();
            Console.WriteLine("Создание заявки №" + nextOrderNumber);
            DateTime date = ConsoleInput.ReadDate("Введите дату рейса (дд.мм.гггг): ");
            string from = ConsoleInput.ReadString("Введите пункт отправления: ");
            string to = ConsoleInput.ReadString("Введите пункт назначения: ");
            double weight = ConsoleInput.ReadPositiveDouble("Введите вес груза, кг: ");

            Order order = new Order(nextOrderNumber, date, from, to,
                BodyType, weight);
            pendingOrders.Add(order);
            nextOrderNumber++;
            Console.WriteLine("Заявка создана!");
        }

        // 3. Список заявок
        private void ShowOrders()
        {
            PrintHeader();
            Console.WriteLine("Ожидают распределения:");
            if (pendingOrders.Count == 0)
            {
                Console.WriteLine("  нет заявок");
            }
            foreach (Order order in pendingOrders)
            {
                Console.WriteLine("  " + order.GetInfo());
            }
            Console.WriteLine("Распределены на рейсы:");
            if (dispatcher.GetTrips().Count == 0)
            {
                Console.WriteLine("  нет заявок");
            }
            foreach (Trip trip in dispatcher.GetTrips())
            {
                Console.WriteLine("  " + trip.GetOrder().GetInfo() +
                    " -> рейс №" + trip.GetNumber());
            }
        }

        // 4. Диспетчер создает рейс для заявки и пытается назначить автомобиль
        private void DistributeOrder()
        {
            PrintHeader();
            if (pendingOrders.Count == 0)
            {
                Console.WriteLine("Нет заявок, ожидающих распределения.");
                return;
            }
            Console.WriteLine("Заявки, ожидающие распределения:");
            for (int i = 0; i < pendingOrders.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + pendingOrders[i].GetInfo());
            }
            int choice = ConsoleInput.ReadInt(
                "Введите номер заявки в списке (0 - отмена): ", 0, pendingOrders.Count);
            if (choice == 0)
            {
                return;
            }
            Order order = pendingOrders[choice - 1];
            pendingOrders.Remove(order);

            Trip trip = dispatcher.DistributeOrder(order);
            Console.WriteLine("Создан рейс №" + trip.GetNumber() + ".");
            if (dispatcher.AssignCar(trip))
            {
                Console.WriteLine("На рейс назначен автомобиль: " +
                    trip.GetCar().GetInfo());
            }
            else
            {
                Console.WriteLine("Рейс ожидает автомобиля (пункт 5 меню).");
            }
        }

        // 5. Повторное назначение автомобиля на рейс без автомобиля
        private void AssignCarToTrip()
        {
            PrintHeader();
            List<Trip> waiting = new List<Trip>();
            foreach (Trip trip in dispatcher.GetTrips())
            {
                if (trip.GetStatus() == TripStatus.Assigned)
                {
                    waiting.Add(trip);
                }
            }
            if (waiting.Count == 0)
            {
                Console.WriteLine("Нет рейсов, ожидающих автомобиля.");
                return;
            }
            Console.WriteLine("Рейсы без автомобиля:");
            for (int i = 0; i < waiting.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + waiting[i].GetInfo());
            }
            int choice = ConsoleInput.ReadInt(
                "Введите номер рейса в списке (0 - отмена): ", 0, waiting.Count);
            if (choice == 0)
            {
                return;
            }
            Trip selected = waiting[choice - 1];
            if (dispatcher.AssignCar(selected))
            {
                Console.WriteLine("На рейс назначен автомобиль: " +
                    selected.GetCar().GetInfo());
            }
        }

        // 6. Водитель отмечает выполнение рейса и состояние автомобиля
        private void MakeMark()
        {
            PrintHeader();
            List<Trip> active = new List<Trip>();
            foreach (Trip trip in dispatcher.GetTrips())
            {
                if (trip.GetStatus() == TripStatus.InProgress)
                {
                    active.Add(trip);
                }
            }
            if (active.Count == 0)
            {
                Console.WriteLine("Нет рейсов в статусе «выполняется».");
                return;
            }
            Console.WriteLine("Выполняемые рейсы:");
            for (int i = 0; i < active.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + active[i].GetInfo());
            }
            int choice = ConsoleInput.ReadInt(
                "Введите номер рейса в списке (0 - отмена): ", 0, active.Count);
            if (choice == 0)
            {
                return;
            }
            Trip selected = active[choice - 1];
            Driver driver = FindDriver(selected.GetCar());
            if (driver == null)
            {
                Console.WriteLine("Водитель автомобиля не найден!");
                return;
            }
            Console.WriteLine("Водитель: " + driver.GetFIO());
            CarCondition condition = ConsoleInput.ReadCondition(
                "Укажите состояние автомобиля после рейса:");
            string note = ConsoleInput.ReadOptionalString(
                "Введите примечание (можно оставить пустым): ");
            driver.MakeMark(selected, condition, note);
        }

        // Ищет водителя, за которым закреплен автомобиль
        private Driver FindDriver(Car car)
        {
            foreach (Driver driver in autobase.GetDrivers())
            {
                if (driver.GetCar() == car)
                {
                    return driver;
                }
            }
            return null;
        }

        // 7. Список рейсов
        private void ShowTrips()
        {
            PrintHeader();
            Console.WriteLine("Рейсы:");
            if (dispatcher.GetTrips().Count == 0)
            {
                Console.WriteLine("  рейсов пока нет");
            }
            foreach (Trip trip in dispatcher.GetTrips())
            {
                Console.WriteLine("  " + trip.GetInfo());
            }
        }

        // 8. Изменение состояния автомобиля (например, после поломки)
        private void ChangeCarCondition()
        {
            PrintHeader();
            List<Car> cars = autobase.GetCars();
            Console.WriteLine("Автомобили автобазы:");
            for (int i = 0; i < cars.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + cars[i].GetInfo());
            }
            int choice = ConsoleInput.ReadInt(
                "Введите номер автомобиля в списке (0 - отмена): ", 0, cars.Count);
            if (choice == 0)
            {
                return;
            }
            CarCondition condition = ConsoleInput.ReadCondition(
                "Укажите новое состояние автомобиля:");
            cars[choice - 1].SetCondition(condition);
            Console.WriteLine("Состояние изменено: " + cars[choice - 1].GetInfo());
        }
    }
}
