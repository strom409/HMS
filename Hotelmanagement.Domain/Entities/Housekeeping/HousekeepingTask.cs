using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Entities.Housekeeping
{
    public class HousekeepingTask : BaseEntity
    {
        public int RoomId { get; set; }
        public int? AssignedToId { get; set; }

        public HousekeepingTaskType Type { get; set; }
        public HousekeepingTaskStatus Status { get; set; } = HousekeepingTaskStatus.Pending;
        public string? Remarks { get; set; }

        public DateTime? AssignedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsPriority { get; set; }    // For VIP arrivals


        public Room Room { get; set; } = null!;
    }
}
