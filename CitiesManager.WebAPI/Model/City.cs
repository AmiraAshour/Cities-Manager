using System.ComponentModel.DataAnnotations;

namespace CitiesManager.WebAPI.Model
{
  public class City
  {
    [Key] 
    public Guid CityID { get; set; }
    public string? CityName { get; set; }
  }
}
