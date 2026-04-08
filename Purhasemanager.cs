using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace labanomer1
{
    public class PurchaseManager
    {
        public List<Purchase> Purchases { get; private set; }

        public PurchaseManager()
        {
            Purchases = new List<Purchase>();
            LoadPurchases();
        }

        public void AddPurchase(Purchase purchase)
        {
            if (purchase == null)
            {
                throw new ArgumentNullException(nameof(purchase));
            }
            Purchases.Add(purchase);
            SavePurchases();
        }

        public void RemovePurchase(Purchase purchase)
        {
            if (purchase == null)
            {
                throw new ArgumentNullException(nameof(purchase));
            }
            Purchases.Remove(purchase);
            SavePurchases();
        }

        public List<Purchase> GetPurchasesByCategory(Category category)
        {
            return Purchases.Where(p => p.Category == category).ToList();
        }

        public List<Purchase> GetAllPurchases()
        {
            return Purchases.ToList();
        }

        private void SavePurchases()
        {
            File.WriteAllLines("purchases.txt", Purchases.Select(p =>
                $"{p.Name}|{p.Price}|{(int)p.Category}|{p.Date.ToString("yyyy-MM-dd HH:mm:ss")}"));
        }

        private void LoadPurchases()
        {
            if (File.Exists("purchases.txt"))
            {
                var lines = File.ReadAllLines("purchases.txt");
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 4)
                    {
                        if (decimal.TryParse(parts[1], out decimal price))
                        {
                            Category category = (Category)Enum.Parse(typeof(Category), parts[2]);
                            if (DateTime.TryParse(parts[3], out DateTime date))
                            {
                                Purchases.Add(new Purchase(parts[0], price, category, date));
                            }
                        }
                    }
                }
            }
        }
    }
}