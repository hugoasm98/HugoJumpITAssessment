namespace HugoJumpITAssessment.DbModels.Tables;

public class Product(int quantity, string name)
{
    public int Id { get; init; }
    public int Quantity { get; set; } = quantity;
    public string Name { get; set; } = name;
}