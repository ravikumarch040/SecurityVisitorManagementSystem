using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.SharedKernel;

namespace VMS.Application.Features.Visits.Commands;

public class UploadVisitorPhotoCommandHandler : IRequestHandler<UploadVisitorPhotoCommand, Result<string>>
{
    private readonly IAppDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public UploadVisitorPhotoCommandHandler(IAppDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<Result<string>> Handle(UploadVisitorPhotoCommand request, CancellationToken cancellationToken)
    {
        var visit = await _context.Visits
            .Include(v => v.Visitor)
            .FirstOrDefaultAsync(v => v.Id == request.VisitId, cancellationToken);

        if (visit == null)
            return Result.Failure<string>("Visit not found.");

        var filePath = await _fileStorage.SaveFileAsync(request.PhotoStream, request.FileName, "photos", cancellationToken);
        visit.Visitor.PhotoPath = filePath;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(_fileStorage.GetFileUrl(filePath));
    }
}
