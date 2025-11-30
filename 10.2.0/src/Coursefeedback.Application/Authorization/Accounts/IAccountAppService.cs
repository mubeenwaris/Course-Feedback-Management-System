using Abp.Application.Services;
using Coursefeedback.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace Coursefeedback.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}
