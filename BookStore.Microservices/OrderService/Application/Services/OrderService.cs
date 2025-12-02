using AutoMapper;
using OrderService.Domain.Entities;
using OrderService.Domain.Interfaces;
using OrderService.Application.DTOs;
using OrderService.Application.Requests;

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _orderRepo;
    private readonly IRepository<OrderItem> _orderItemRepo;
    private readonly IRepository<Product> _productRepo;
    private readonly IRepository<Inventory> _inventoryRepo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public OrderService(
        IRepository<Order> orderRepo,
        IRepository<OrderItem> orderItemRepo,
        IRepository<Product> productRepo,
        IRepository<Inventory> inventoryRepo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _orderRepo = orderRepo;
        _orderItemRepo = orderItemRepo;
        _productRepo = productRepo;
        _inventoryRepo = inventoryRepo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            CreatedAt = DateTime.UtcNow,
            Status = OrderStatus.Pending
        };

        await _orderRepo.AddAsync(order);

        decimal total = 0m;
        foreach (var it in request.Items)
        {
            var product = await _productRepo.GetByIdAsync(it.ProductId);
            if (product == null) throw new KeyNotFoundException($"Product {it.ProductId} not found");

            var inv = (await _inventoryRepo.ListAsync()).FirstOrDefault(i => i.ProductId == it.ProductId);
            if (inv == null || inv.Quantity < it.Quantity) throw new InvalidOperationException($"Insufficient inventory for product {it.ProductId}");


            inv.Quantity -= it.Quantity;
            _inventoryRepo.Update(inv);

            var oi = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = it.ProductId,
                Quantity = it.Quantity,
                UnitPrice = product.Price
            };
            await _orderItemRepo.AddAsync(oi);
            order.Items.Add(oi);

            total += product.Price * it.Quantity;
        }


        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Amount = total,
            Status = PaymentStatus.Created,
            Provider = null
        };
        await _orderRepo.Update(order); 
        await _orderItemRepo.AddAsync(new OrderItem()); /
        await _uow.SaveChangesAsync();
        _publisher.Publish(
            exchange: "order_exchange",
            routingKey: "order.created",
            message: new
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId
            }
        );
        var dto = _mapper.Map<OrderDto>(order);
        return dto with { Total = total };
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id)
    {
        var order = await _orderRepo.GetByIdAsync(id);
        if (order == null) return null;
        var dto = _mapper.Map<OrderDto>(order);
        var total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        return dto with { Total = total };
    }

    public async Task<IEnumerable<OrderDto>> ListByCustomerAsync(Guid customerId)
    {
        var list = (await _orderRepo.ListAsync()).Where(o => o.CustomerId == customerId);
        var dtos = list.Select(o =>
        {
            var dto = _mapper.Map<OrderDto>(o);
            var total = o.Items.Sum(i => i.UnitPrice * i.Quantity);
            return dto with { Total = total };
        });
        return dtos;
    }

    public async Task UpdateStatusAsync(Guid orderId, string status)
    {
        var order = await _orderRepo.GetByIdAsync(orderId);
        if (order == null) throw new KeyNotFoundException("Order not found");
        if (!Enum.TryParse<OrderStatus>(status, true, out var parsed)) throw new ArgumentException("Invalid status");
        order.Status = parsed;
        _orderRepo.Update(order);
        await _uow.SaveChangesAsync();
    }
}
