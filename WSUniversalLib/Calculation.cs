namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0 || discount < 0 || discount > 100 || float.IsNaN(price) || float.IsInfinity(price) || float.IsNaN(discount) || float.IsInfinity(discount))
            {
                return -1;
            }

            float categoryCoefficient;
            if (categoryId == 1) { categoryCoefficient = 2.3f; }
            else if (categoryId == 2) { categoryCoefficient = 4.5f; }
            else { return -1; }

            float supplierLoss;
            if (supplierId == 1) { supplierLoss = 0.001f; }
            else if (supplierId == 2) { supplierLoss = 0.005f; }
            else { return -1; }

            double discountedPrice = price * (1.0 - discount / 100.0);
            double baseQuantity = count * discountedPrice * categoryCoefficient;
            double totalQuantity = baseQuantity / (1.0 - supplierLoss);
            if (double.IsNaN(totalQuantity) || double.IsInfinity(totalQuantity) || totalQuantity > int.MaxValue)
            {
                return -1;
            }

            return (int)System.Math.Ceiling(totalQuantity);
        }
    }
}
