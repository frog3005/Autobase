namespace TrpoLab
{
    class Car
    {
        private string plateNumber;
        private string brand;
        private double capacity;
        private string bodyType;
        private CarCondition condition;

        public Car(string plateNumber, string brand, double capacity,
            string bodyType,
            CarCondition condition = CarCondition.Serviceable)
        {
            this.plateNumber = plateNumber;
            this.brand = brand;
            this.capacity = capacity;
            this.bodyType = bodyType;
            this.condition = condition;
        }

        // Проверяет, находится ли автомобиль в исправном состоянии
        public bool IsServiceable()
        {
            return condition == CarCondition.Serviceable;
        }

        // Проверяет, соответствует ли автомобиль заявке
        public bool Matches(Order order)
        {
            if (!IsServiceable())
            {
                return false;
            }
            return bodyType == order.GetBodyType() &&
                capacity >= order.GetWeight();
        }

        public CarCondition GetCondition()
        {
            return condition;
        }

        public void SetCondition(CarCondition condition)
        {
            this.condition = condition;
        }

        // Лаб. 7: сведения об автомобиле для вывода в консоль
        public string GetInfo()
        {
            return plateNumber + ", " + brand +
                ", грузоподъемность: " + capacity + " кг, состояние: " +
                Texts.ToRussian(condition);
        }
    }
}
