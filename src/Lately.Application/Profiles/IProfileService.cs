namespace Lately.Application.Profiles;

public interface IProfileService
{
    Task<GetProfileResult> GetCurrentAsync(CancellationToken cancellationToken);

    Task<UpdateProfileResult> UpdateCurrentAsync(
        UpdateProfileCommand command,
        CancellationToken cancellationToken);
}
