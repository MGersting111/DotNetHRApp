using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class WorkingHour
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public DateTime Date { get; set; }

    public double Hours { get; set; }

    [ForeignKey("Employee")]
    public int EmpId { get; set; }

    [JsonIgnore]
    public Employee? Employee { get; set; } 
}