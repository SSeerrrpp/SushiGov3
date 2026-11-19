using System;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IProfileService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        ProfileStats GetStatistics(Guid sessionToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        UpdateFavoriteColorStatus UpdateFavoriteColor(Guid sessionToken, string favoriteColor);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        UpdateAvatarStatus UpdateAvatar(Guid sessionToken, byte avatarId);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        PlayerProfileResult GetPlayerProfile(Guid sessionToken, string username);
    }
}
