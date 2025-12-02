using AutoMapper;
using OrderService.Domain.Entities;
using OrderService.Domain.Interfaces;
using OrderService.Application.DTOs;
using OrderService.Application.Requests;

public class CustomerService : ICustomerService
{
    private readonly IRepository<Customer> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CustomerService(IRepository<Customer> repo, IUnitOfWork uow, IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request)
    {
        var entity = _mapper.Map<Customer>(request);
        entity.Id = Guid.NewGuid();
        await _repo.AddAsync(entity);
        await _uow.SaveChangesAsync();

        _publisher.Publish(
            "customer_exchange",
            "customer.created",
            new { entity.Id, entity.Name, entity.Email }
        );
        
        return _mapper.Map<CustomerDto>(entity);
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e == null ? null : _mapper.Map<CustomerDto>(e);
    }

    public async Task<IEnumerable<CustomerDto>> ListAsync()
    {
        var list = await _repo.ListAsync();
        return list.Select(x => _mapper.Map<CustomerDto>(x));
    }
}
