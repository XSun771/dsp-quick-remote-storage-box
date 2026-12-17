namespace QuickRemoteStorageBox.Game
{
    public sealed class ItemStack
    {
        public int ItemId;
        public int Count;

        public ItemStack(int itemId, int count)
        {
            ItemId = itemId;
            Count = count;
        }
    }
}
