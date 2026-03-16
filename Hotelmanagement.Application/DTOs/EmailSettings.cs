namespace Hotelmanagement.Application.DTOs
{
    public class EmailSettings
    {
        public required EmailSend EmailSend { get; set; }
        public required DeploymentMode DeploymentMode { get; set; }
    }

    public class EmailSend
    {
        public required string FromEmail { get; set; }
        public required string UserName { get; set; }
        public required string Pass { get; set; }
        public required string Host { get; set; }
        public required int Port { get; set; }
        public required bool EnableSsl { get; set; }
        public required bool UseDefaultCredentials { get; set; }
    }

    public class DeploymentMode
    {
        public required string IsLive { get; set; }
        public required string ToEmailAddress { get; set; }
        //public required string BCCEmailAddress { get; set; }
    }
}
