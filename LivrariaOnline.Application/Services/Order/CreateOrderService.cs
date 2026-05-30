using LivrariaOnline.Application.DTOs.Order;
using LivrariaOnline.Application.Interfaces.Order;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Order;

public class CreateOrderService(
    IBookRepository bookRepository,
    IOrderRepository orderRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICreateOrder
{
    public async Task<OrderResponse> Execute(int userId, CreateOrderRequest request)
    {
        if (await userRepository.GetByIdAsync(userId) is null)
        {
            throw new NotFoundException("Usuario nao encontrado.");
        }

        if (request.Items.Count == 0)
        {
            throw new AppValidationException("O pedido precisa ter pelo menos um item.");
        }

        var order = new LivrariaOnline.Domain.Entities.Order(userId);

        foreach (var itemRequest in request.Items)
        {
            var book = await bookRepository.GetByIdAsync(itemRequest.BookId)
                ?? throw new AppValidationException($"Livro {itemRequest.BookId} nao encontrado.");

            if (itemRequest.Quantity <= 0)
            {
                throw new AppValidationException("A quantidade de cada item precisa ser maior que zero.");
            }

            try
            {
                book.DecreaseStock(itemRequest.Quantity);
            }
            catch (InvalidOperationException exception)
            {
                throw new AppValidationException(exception.Message);
            }

            order.AddItem(new OrderItem(book.Id, book.Title, itemRequest.Quantity, book.Price));
        }

        order.Validate();
        await orderRepository.AddAsync(order);
        await unitOfWork.CommitAsync();

        return ResponseMapper.ToOrderResponse(order);
    }
}
