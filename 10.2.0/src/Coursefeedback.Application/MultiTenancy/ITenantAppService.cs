using Abp.Application.Services;
using Coursefeedback.MultiTenancy.Dto;

namespace Coursefeedback.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

