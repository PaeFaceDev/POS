using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record OpenShiftCommand(OpenShiftDto ShiftDto) : IRequest<Guid>;
public record CloseShiftCommand(Guid Id, CloseShiftDto ShiftDto) : IRequest<bool>;
