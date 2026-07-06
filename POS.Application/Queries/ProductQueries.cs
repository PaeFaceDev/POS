using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetAllProductsQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<ProductDto>>;
public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
public record GetProductByBarcodeQuery(string Barcode) : IRequest<ProductDto?>;
