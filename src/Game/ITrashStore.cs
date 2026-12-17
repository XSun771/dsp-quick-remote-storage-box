namespace QuickRemoteStorageBox.Game
{
    public interface ITrashStore
    {
        int Cursor { get; }
        TrashObject Read(int index);
        int AddToBag(int itemId, int count, int inc);
        void Remove(int index);
    }
}
