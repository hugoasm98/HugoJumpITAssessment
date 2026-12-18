using HugoZeissAssessment.DbModels.Tables;

namespace HugoZeissAssessment.DTOs.ApiResponses;

public class ApiResGetProducts
{
    public List<Product> Products { get; set; } = [];
}