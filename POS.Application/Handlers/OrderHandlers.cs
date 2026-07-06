using MediatR;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, bool>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id);
        if (order == null) return false;

        order.CustomerName = request.Order.CustomerName ?? order.CustomerName;
        order.CustomerId = request.Order.CustomerId ?? order.CustomerId;
        order.EmployeeId = request.Order.EmployeeId ?? order.EmployeeId;
        order.ShiftId = request.Order.ShiftId ?? order.ShiftId;
        order.PromotionId = request.Order.PromotionId ?? order.PromotionId;
        order.Notes = request.Order.Notes ?? order.Notes;

        await _orderRepository.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, bool>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id);
        if (order == null) return false;

        if (Enum.TryParse<OrderStatus>(request.Status, out var status))
        {
            order.Status = status;
            await _orderRepository.UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        return false;
    }
}

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, bool>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id);
        if (order == null) return false;

        await _orderRepository.DeleteAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
