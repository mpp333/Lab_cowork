namespace Lab5.Core.Storage;

public class Warehouse
{
    public Warehouse(long warehouseId, string name, WarehouseType type)
    {
        WarehouseID = warehouseId;
        Name = name;
        Type = type;
    }

    public long WarehouseID { get; }

    public string Name { get; }

    public WarehouseType Type { get; }
}