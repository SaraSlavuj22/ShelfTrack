using static ShelfTrack.Models.Enums;

namespace ShelfTrack.Services
{
    /// Labels - srpski nazivi za statuse i stanja primerka
    public static class Labels
    {
        /// Status - naziv statusa primerka
        public static string Status(CopyStatus status)
        {
            switch (status)
            {
                case CopyStatus.Available: return "Dostupna";
                case CopyStatus.Lent: return "Pozajmljena";
                case CopyStatus.Lost: return "Izgubljena";
                default: return status.ToString();
            }
        }

        /// Condition - naziv fizickog stanja primerka
        public static string Condition(BookCondition condition)
        {
            switch (condition)
            {
                case BookCondition.New: return "Nova";
                case BookCondition.Good: return "Dobra";
                case BookCondition.Worn: return "Pohabana";
                case BookCondition.Damaged: return "Oštećena";
                default: return condition.ToString();
            }
        }
    }
}