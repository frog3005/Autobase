namespace TrpoLab
{
    // Статус рейса: назначен, выполняется, выполнен, отменен
    enum TripStatus
    {
        Assigned,
        InProgress,
        Completed,
        Cancelled
    }

    // Состояние автомобиля: исправен, неисправен, на ремонте
    enum CarCondition
    {
        Serviceable,
        Faulty,
        UnderRepair
    }

    // Перевод значений перечислений для вывода пользователю
    static class Texts
    {
        public static string ToRussian(TripStatus status)
        {
            switch (status)
            {
                case TripStatus.Assigned: return "назначен";
                case TripStatus.InProgress: return "выполняется";
                case TripStatus.Completed: return "выполнен";
                default: return "отменен";
            }
        }

        public static string ToRussian(CarCondition condition)
        {
            switch (condition)
            {
                case CarCondition.Serviceable: return "исправен";
                case CarCondition.Faulty: return "неисправен";
                default: return "на ремонте";
            }
        }
    }
}
