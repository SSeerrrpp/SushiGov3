namespace SushiGo.DataAccess.Entities
{
    public enum RoomStatus : byte
    {
        Waiting = 0,
        InProgress = 1,
        Finished = 2,

        Cancelled = 3
    }
}
