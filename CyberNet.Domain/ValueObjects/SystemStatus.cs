namespace CyberNet.Domain.ValueObjects
{
    public class SystemStatus
    {
        public static readonly SystemStatus Online = new("Online", "#00FF41");
        public static readonly SystemStatus Anomaly = new("Anomaly", "#FF00FF");
        public static readonly SystemStatus Maintenance = new("Maintenance", "#FFA500");
        
        public string Status { get; private set; }
        public string Color { get; private set; }
        
        private SystemStatus(string status, string color)
        {
            Status = status;
            Color = color;
        }
        
        public static SystemStatus FromString(string status)
        {
            return status.ToLower() switch
            {
                "online" => Online,
                "anomaly" => Anomaly,
                "maintenance" => Maintenance,
                _ => Online
            };
        }
        
        public override string ToString() => Status;
        public override bool Equals(object? obj) => obj is SystemStatus other && Status == other.Status;
        public override int GetHashCode() => Status.GetHashCode();
    }
}
