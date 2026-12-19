#region Customer Application Service
using LearningCRM.Application.Customers.DTOs;
using LearningCRM.Application.Customers.Interfaces;
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.Customers.Services;

public sealed class CustomerService(ICustomerRepository repository) : ICustomerService
{
    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => repository.GetByIdAsync(id, cancellationToken);

    public async Task<CustomerWriteResult> CreateAsync(
        CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var phoneNumber = request.PhoneNumber.Trim();

        if (await repository.PhoneExistsAsync(phoneNumber, cancellationToken: cancellationToken))
            return new(CustomerWriteStatus.DuplicatePhoneNumber);

        var customer = new Customer
        {
            FullName = request.FullName.Trim(),
            PhoneNumber = phoneNumber,
            Email = request.Email?.Trim(),
            IsActive = true
        };

        repository.Add(customer);

        if (!await repository.TrySaveChangesAsync(cancellationToken))
            return new(CustomerWriteStatus.DuplicatePhoneNumber);

        return new(CustomerWriteStatus.Success, customer);
    }

    public async Task<CustomerWriteResult> UpdateAsync(
        int id, UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await repository.GetForWriteAsync(id, cancellationToken);

        if (customer is null)
            return new(CustomerWriteStatus.NotFound);

        var phoneNumber = request.PhoneNumber.Trim();

        if (await repository.PhoneExistsAsync(phoneNumber, id, cancellationToken))
            return new(CustomerWriteStatus.DuplicatePhoneNumber);

        // Do not silently change the active status or dereference a null bool?.
        if (request.IsActive is not bool isActive)
            return new(CustomerWriteStatus.InvalidIsActive);

        customer.FullName = request.FullName.Trim();
        customer.PhoneNumber = phoneNumber;
        customer.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        customer.IsActive = isActive;

        if (!await repository.TrySaveChangesAsync(cancellationToken))
            return new(CustomerWriteStatus.DuplicatePhoneNumber);

        return new(CustomerWriteStatus.Success, customer);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await repository.GetForWriteAsync(id, cancellationToken);

        if (customer is null)
            return false;

        repository.Remove(customer);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<CustomerPageResult> GetAllAsync(
        string? search, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (page < 1)
            page = 1;

        if (pageSize < 1 || pageSize > 100)
            return new(null, "تعداد رکوردهای هر صفحه باید بین 1 تا 100 باشد.");

        var skip = ((long)page - 1) * pageSize;

        if (skip > int.MaxValue)
            return new(null, "شماره صفحه بیش از حد بزرگ هست .");

        var searchText = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var (customers, totalCount) = await repository.SearchAsync(
            searchText, (int)skip, pageSize, cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new(new CustomerPageDto(customers, totalCount, page, pageSize, totalPages));
    }
}
#endregion
