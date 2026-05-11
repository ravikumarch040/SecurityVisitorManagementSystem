using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.VisitorTypes;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.VisitorTypes.Commands;

public class CreateVisitorTypeCommandHandler : IRequestHandler<CreateVisitorTypeCommand, Result<VisitorTypeDto>>
{
    private readonly IAppDbContext _context;

    public CreateVisitorTypeCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<VisitorTypeDto>> Handle(CreateVisitorTypeCommand request, CancellationToken cancellationToken)
    {
        var visitorType = new VisitorType
        {
            TenantId = request.TenantId,
            LocationId = request.LocationId,
            Name = request.Name,
            Description = request.Description,
            SortOrder = request.SortOrder
        };

        _context.VisitorTypes.Add(visitorType);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new VisitorTypeDto(
            visitorType.Id, visitorType.LocationId, visitorType.Name,
            visitorType.Description, visitorType.IsActive, visitorType.SortOrder, 0, 0));
    }
}
