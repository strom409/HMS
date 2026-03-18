namespace Hotelmanagement.Domain.Enums
{
    public enum HousekeepingTaskType
    {
        Cleaning,
        DeepCleaning,
        Maintenance,
        TouchUp,
        Inspection
    }

    public enum HousekeepingTaskStatus
    {
        Pending,
        Assigned,
        InProgress,
        Completed,
        Cancelled
    }
    public enum RoomCleaningStatus
    {
        Dirty = 0,          // Guest just checked out
        InProcess = 1,      // Housekeeper is currently cleaning
        Clean = 2,          // Cleaned but not yet inspected
        Inspected = 3,      // Ready for a new guest (Front Office can see this)
        OutOfOrder = 4,     // Maintenance issue (not sellable)
        PickUp = 5          // Minor touch-up needed (e.g., after a stay-over)
    }
}
