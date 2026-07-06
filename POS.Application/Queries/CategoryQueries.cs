using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetAllCategoriesQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<CategoryDto>>;
public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDto?>;
public record GetActiveCategoriesQuery() : IRequest<IEnumerable<CategoryDto>>;
