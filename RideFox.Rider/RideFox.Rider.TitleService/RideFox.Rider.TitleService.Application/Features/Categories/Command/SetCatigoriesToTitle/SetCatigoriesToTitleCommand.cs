using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Domain.Interfaces;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Application.Features.Categories.Command.SetCatigoriesToTitle;

public record SetCatigoriesToTitleCommand(Guid TitleId, ICollection<Guid> CategoriesId) : ICommand;

public class SetCategoriesToTitleCommandHandler : ICommandHandler<SetCatigoriesToTitleCommand>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ITransactionContext _transaction;
    private readonly ILogger<SetCategoriesToTitleCommandHandler> _logger;

    public SetCategoriesToTitleCommandHandler(
        ITitleServiceDbContext context,
        ITransactionContext transaction,
        ILogger<SetCategoriesToTitleCommandHandler> logger)
    {
        _context = context;
        _transaction = transaction;
        _logger = logger;
    }

    public async Task<UnitResult<Error>> Handle(SetCatigoriesToTitleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var titleCategories = await _context.TitleCategories
            .Where(x => x.TitleId == request.TitleId)
            .ToListAsync(cancellationToken);

            await _transaction.Begin(cancellationToken);

            _context.TitleCategories.RemoveRange(titleCategories);
            await _context.SaveChanges(cancellationToken);

            _context.TitleCategories.AddRange(request.CategoriesId.Select(categoryId => new TitleCategory
            {
                TitleId = request.TitleId,
                CategoryId = categoryId
            }));

            await _context.SaveChanges(cancellationToken);
            await _transaction.Commit(cancellationToken);

            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            await _transaction.Rollback(cancellationToken);

            return _logger.Error(new UnknowError($"Не удалось установить категории для произведения с ID={request.TitleId}", ex), request);
        }
    }
}