namespace Hotelmanagement.Domain.Enums
{
    internal class OrderEnum
    {
    }
    public enum OrderType { DineIn, RoomService, Takeaway }
    public enum OrderStatus { Pending, InProgress, InKitchen, PartiallyServed, Served, Completed, Cancelled }
    public enum TableStatus { Available, Occupied, Reserved, OutOfOrder }
    public enum PaymentMethod { Cash, Card, UPI, DigitalWallet, RoomCharge }
    public enum PaymentStatus
    {
        Pending,
        Partial,
        Paid
    } 
   
}
