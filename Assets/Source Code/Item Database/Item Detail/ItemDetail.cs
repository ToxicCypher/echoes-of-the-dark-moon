/* This is a ItemDefinition front-end. This will be transacted with for desplay purposes.
 * The general need for this is to be able to track item quantity. 
 */

public class ItemDetail
{

    public string name { get; set; }
    public int quantity { get; set; }
    public ItemDefinition definition { get; set; }

    public ItemDetail(string name, int quantity)
    {
        this.name = name;
        this.quantity = quantity;
        this.definition = ItemDatabase.GetItemDatabaseRecord(name);
    }

}