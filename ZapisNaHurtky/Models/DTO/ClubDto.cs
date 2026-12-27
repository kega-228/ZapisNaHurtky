namespace ZapisNaHurtky.Models.DTO;

public class ClubDto
{
    public string Name { get; set; }
    public string Category { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public int Capacity { get; set; }
}

public class ClubResponseDto : ClubDto
{
    public int Id { get; set; }
}

public class ClubDetailsDto : ClubResponseDto
{
    public int FreePlaces { get; set; }
}