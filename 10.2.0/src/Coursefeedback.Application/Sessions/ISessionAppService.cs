using Abp.Application.Services;
using Coursefeedback.Sessions.Dto;
using System.Threading.Tasks;

namespace Coursefeedback.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
