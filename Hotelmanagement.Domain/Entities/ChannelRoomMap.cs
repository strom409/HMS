using Hotelmanagement.Domain.Entities.Rooms;

namespace Hotelmanagement.Domain.Entities
{
    public sealed class ChannelRoomMap
    {
        public int Id { get; set; }

        public int ChannelId { get; set; }
        public Channel? Channel { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public string ExternalRoomCode { get; set; } = null!;
    }
}
