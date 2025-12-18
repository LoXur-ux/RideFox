using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;
using System.Linq.Expressions;

namespace RideFox.Rider.TitleService.Application.Features.Categories.Queries.GetCategories;

public class GetCategoriesQueryHandler : IQueryHandler<GetCategoriesQuery, GetCategoriesQueryResponse>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ILogger<GetCategoriesQueryHandler> _logger;

    public GetCategoriesQueryHandler(ITitleServiceDbContext context, ILogger<GetCategoriesQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetCategoriesQueryResponse, Error>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var result = request.Filter is null || string.IsNullOrEmpty(request.Filter.Name)
                ? await GetAllCategories(cancellationToken)
                : await GetCategoriesByFilter(request.Filter, cancellationToken);

            return new GetCategoriesQueryResponse(result);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknowError("Не удалось получить категории", ex), request);
        }
    }

    private async Task<ICollection<GetCategoriesQueryResponseValue>> GetAllCategories(CancellationToken cancellationToken)
    {
        return await _context.Categories
            .AsNoTracking()
            .Select(x => new GetCategoriesQueryResponseValue(x.Id, x.Name, x.Description))
            .ToListAsync(cancellationToken);
    }

    private async Task<ICollection<GetCategoriesQueryResponseValue>> GetCategoriesByFilter(GetCategoriesQueryFilter filter, CancellationToken cancellationToken)
    {
        Expression<Func<Category, bool>> predicate = (category) => category.Name.Contains(filter.Name);

        return await _context.Categories
            .AsNoTracking()
            .Where(predicate)
            .Select(x => new GetCategoriesQueryResponseValue(x.Id, x.Name, x.Description))
            .ToListAsync(cancellationToken);
    }

}