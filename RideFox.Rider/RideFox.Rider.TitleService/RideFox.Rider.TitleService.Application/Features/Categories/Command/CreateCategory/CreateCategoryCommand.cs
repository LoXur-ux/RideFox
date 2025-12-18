using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Application.Features.Categories.Command.CreateCategory;

public record CreateCategoryCommand(string Name, string Desc) : ICommand<CreateCategoryCommandResponse>;

public record CreateCategoryCommandResponse(Guid Id, string Name, string Description);

public class CreateCategoryCommandHandler : ICommandHandler<CreateCategoryCommand, CreateCategoryCommandResponse>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ILogger<CreateCategoryCommandHandler> _logger;

    public CreateCategoryCommandHandler(ITitleServiceDbContext context, ILogger<CreateCategoryCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<CreateCategoryCommandResponse, Error>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var isExist = await _context.Categories.AnyAsync(x => x.Name == request.Name, cancellationToken);
            if (isExist)
            {
                return new AlreadyExistError(nameof(request.Name), request.Name);
            }

            var category = _context.Categories
                .Add(new Category
                {
                    Name = request.Name,
                    Description = request.Desc,
                })
                .Entity;

            await _context.SaveChanges(cancellationToken);

            return new CreateCategoryCommandResponse(category.Id, category.Name, category.Description);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknowError("Не удалось создать новую категорию", ex), request);
        }
    }
}