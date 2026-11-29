using System;
using System.Collections.Generic;
using System.ServiceModel;
using SushiGo.Domain;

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
        PlayerProfile GetPlayerProfile(Guid sessionToken, string username);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        PlayerNotifications GetNotifications(Guid sessionToken);


        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        List<LeaderboardEntry> GetLeaderboard(Guid sessionToken, LeaderboardCategory category);
    }
}
