using HugoJumpITAssessment.DbModels.Tables;

namespace HugoJumpITAssessment.DTOs.ApiResponses;

public class ApiResGetProducts
{
    public List<Product> Products { get; set; } = [];
}