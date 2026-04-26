namespace DealerStockApi.Features.Cars;

public sealed class CarDto
{
    public int Id { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public int StockLevel { get; set; }
}

internal sealed class CarRow
{
    public int Id { get; set; }
    public int DealerId { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public int StockLevel { get; set; }
}

public sealed class AddCarRequest
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public int StockLevel { get; set; }
}

public sealed class RemoveCarRequest
{
    public int CarId { get; set; }
}

public sealed class GetCarRequest
{
    public int CarId { get; set; }
}

public sealed class ListCarsResponse
{
    public List<CarDto> Cars { get; set; } = [];
}

public sealed class UpdateStockRequest
{
    public int CarId { get; set; }
    public int StockLevel { get; set; }
}

public sealed class SearchCarsRequest
{
    public string? Make { get; set; }
    public string? Model { get; set; }
}
