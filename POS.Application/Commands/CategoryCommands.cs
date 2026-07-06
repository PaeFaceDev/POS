using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreateCategoryCommand(CreateCategoryDto CategoryDto) : IRequest<Guid>;
public record UpdateCategoryCommand(Guid Id, UpdateCategoryDto CategoryDto) : IRequest<bool>;
public record DeleteCategoryCommand(Guid Id) : IRequest<bool>;
