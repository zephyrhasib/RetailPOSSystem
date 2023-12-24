using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Services
{
    internal class SaleService
    {
        private SaleRepository saleRepository = new SaleRepository();
        private SaleLineItemRepository saleLineItemRepository = new SaleLineItemRepository();

        public int StartNewSale(SaleModel sale)
        {
            // Assuming AddSale method in SaleRepository returns the new SaleID.
            return saleRepository.AddSale(sale);
        }

        public void AddSaleLineItem(SaleLineItemModel item)
        {
            item.TotalPrice = item.QuantitySold * item.PricePerUnit;
            saleLineItemRepository.AddSaleLineItem(item);
        }

        // Additional methods can be added here as needed
    }
}
