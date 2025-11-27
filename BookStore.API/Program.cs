var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers()
    .AddFluentValidation(cfg => {
        cfg.RegisterValidatorsFromAssemblyContaining<CreateCategoryRequestValidator>(); // укажи сборку с валидаторами
    });


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<BookStore.Infrastructure.Data.BookStoreDbContext>(options =>
    options.UseInMemoryDatabase("BookStoreDb"));


builder.Services.AddScoped(typeof(BookStore.Domain.Interfaces.IRepository<>), typeof(BookStore.Infrastructure.Repositories.EfRepository<>));
builder.Services.AddScoped<BookStore.Domain.Interfaces.IUnitOfWork, BookStore.Infrastructure.EfUnitOfWork>();


builder.Services.AddAutoMapper(typeof(BookStore.Application.Profiles.MappingProfile).Assembly);

builder.Services.AddScoped<BookStore.Application.Interfaces.ICategoryService, BookStore.Application.Services.CategoryService>();
builder.Services.AddScoped<BookStore.Application.Interfaces.IProductService, BookStore.Application.Services.ProductService>();
builder.Services.AddScoped<BookStore.Application.Interfaces.ICustomerService, BookStore.Application.Services.CustomerService>();
builder.Services.AddScoped<BookStore.Application.Interfaces.IOrderService, BookStore.Application.Services.OrderService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IShipmentService, ShipmentService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
