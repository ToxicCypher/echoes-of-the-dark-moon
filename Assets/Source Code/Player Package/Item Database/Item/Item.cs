/* This is a ItemMetadata front-end. This will be transacted with for desplay purposes.
 * The general need for this is to be able to track item quantity. 
 */

namespace TCG.Items
{
    public class Item
    {

        public string name { get; set; }
        public int quantity { get; set; }
        public ItemMetadata definition { get; set; }

        public Item(string name, int quantity = 1)
        {
            this.name = name;
            this.quantity = quantity;
            definition = PlayerPackage.ItemDatabaseManager.GetItemDatabaseRecord(name);
        }

    }
}