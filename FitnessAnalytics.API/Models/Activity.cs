public class Activity
{
    public int Id { get; set; }
    public long StravaActivityId { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;       
    public double Distance { get; set; }                   
    public int MovingTime { get; set; }                     
    public int ElapsedTime { get; set; }                    
    public double TotalElevationGain { get; set; }          
    public DateTime StartDate { get; set; }
    public double? AverageSpeed { get; set; }              
    public double? MaxSpeed { get; set; }                  
    public double? AverageHeartrate { get; set; }
    public double? MaxHeartrate { get; set; }
    public double? Calories { get; set; }

    // Navigation property — User ile ilişki
    public User User { get; set; } = null!;
}