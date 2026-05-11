using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class QuestionnaireResponse : TenantEntity
{
    public Guid VisitId { get; set; }
    public Guid QuestionnaireId { get; set; }
    public string Responses { get; set; } = "{}";
    public bool IsPassed { get; set; }

    public Visit Visit { get; set; } = null!;
    public Questionnaire Questionnaire { get; set; } = null!;
}
