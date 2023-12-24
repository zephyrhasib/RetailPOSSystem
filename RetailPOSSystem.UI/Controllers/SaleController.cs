using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPOSSystem.UI.Controllers
{
    internal class SaleController
    {
        private SaleService saleService = new SaleService();

        public void ProcessNewSale(SaleModel sale, List<SaleLineItemModel> lineItems)
        {
            int saleID = saleService.StartNewSale(sale);

            foreach (var item in lineItems)
            {
                item.SaleID = saleID;
                saleService.AddSaleLineItem(item);
            }

            // Additional logic can be added here, such as finalizing the sale, etc.
        }

        // Additional methods to interact with sales can be added here
    }
}
