using IMS.CoreBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.UseCases.PloginInterfaces
{
    public interface IInventoryRepository
    {
        Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name);
        Task<Inventory> UpdateInventoryAsync(Inventory inventory);

        Task<Inventory?>GetInventoryByIdAsync(int inventoryId);
        Task<Inventory?> DeleteInventoryIdAsync(int inventoryId);

    }






}
