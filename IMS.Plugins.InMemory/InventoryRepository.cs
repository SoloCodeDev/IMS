using IMS.CoreBusiness;
using IMS.UseCases.PloginInterfaces;

namespace IMS.Plugins.InMemory
{
    public class InventoryRepository : IInventoryRepository
    {
        private List<Inventory> _inventories;

        public InventoryRepository()
        {
            _inventories = new List<Inventory>()
            {
                new Inventory
                {
                    InventoryId = 1,
                    InventoryName = "Bike Seat",
                    Quantity = 10,
                    Price = 2,
                },
                new Inventory
                {
                    InventoryId = 2,
                    InventoryName = "Bike Body",
                    Quantity = 10,
                    Price = 15,
                },
                new Inventory
                {
                    InventoryId = 3,
                    InventoryName = "Bike Wheel",
                    Quantity = 20,
                    Price = 8,
                },
                new Inventory
                {
                    InventoryId = 4,
                    InventoryName = "Bike Pedal",
                    Quantity = 20,
                    Price = 1,
                }

            };

            
        }

        
        public async Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return await Task.FromResult(_inventories);
            }
            return _inventories.Where(x => x.InventoryName.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<Inventory?> GetInventoryByIdAsync(int inventoryId)
        {
            var inv = _inventories.FirstOrDefault(x => x.InventoryId == inventoryId);
            if(inv != null)
            {
                var clonedInv = new Inventory
                {
                    InventoryId = inv.InventoryId,
                    InventoryName = inv.InventoryName,
                    Quantity = inv.Quantity,
                    Price = inv.Price,
                };
                return await Task.FromResult(clonedInv);
            }
            return await Task.FromResult<Inventory?>(null);
        }

        
        public async Task<Inventory> UpdateInventoryAsync(Inventory inventory)
        {
            var inv = _inventories.FirstOrDefault(i => i.InventoryId == inventory.InventoryId);
            if(inv !=null )
            {
                inv.InventoryName = inventory.InventoryName;
                inv.Quantity = inventory.Quantity;
                inv.Price = inventory.Price;
            }
            return await Task.FromResult(inv!);
        }

        public async Task<Inventory?> DeleteInventoryIdAsync(int inventoryId)
        {
            var inv = _inventories.FirstOrDefault(x => x.InventoryId == inventoryId);
            if (inv != null)
            {
                _inventories.Remove(inv);
            }
            return await Task.FromResult (inv);
        }
    }
}
