using AR.Core.AppServices.Infrastructure;
using AR.Core.Events.Users;
using AR.Core.Persistence.Context;
using AR.Core.Persistence.Repositories.Users;
using AR.NetExt.Utils.Collections;
using JetBrains.Annotations;

namespace AR.Core.AppServices.Users;

public interface IUserAppService {
    Task<IReadOnlyList<(int Id, string Name)>> GetAsync();
}

[UsedImplicitly]
internal sealed class UserAppService : IUserAppService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;

    public UserAppService(IUnitOfWork unitOfWork,
                          IUserRepository userRepository)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
    }

    public Task<IReadOnlyList<(int Id, string Name)>> GetAsync() =>
        _unitOfWork.CommitAsync(async () =>
        {
            var users = await _userRepository.GetAsync();

            _unitOfWork.AddEvent([new UsersListEvent(), new UsersListEvent()]);

            return users.Select(s => (s.Id, s.Name)).AsReadOnlyListExt();
        });
}
