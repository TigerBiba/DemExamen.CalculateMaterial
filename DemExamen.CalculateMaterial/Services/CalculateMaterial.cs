using DemExamen.CalculateMaterial.Model;
using System;
using System.Linq;

namespace DemExamen.Services
{
    public static class CalculateMaterial
    {
        public static int GetCalculate(int productType, int materialType, int count)
        {
            var context = demExamenEntities.GetContext();

            var typeOfMaterial = context.MaterialTypes.FirstOrDefault(x => x.id == materialType);
            var tyoeOfProduct = context.ProductTypes.FirstOrDefault(x => x.id == productType);

            if (typeOfMaterial == null || tyoeOfProduct == null)
                return -1;

            // расчёт количества материала
            return (int)Math.Ceiling(count * tyoeOfProduct.coefficient + (count * tyoeOfProduct.coefficient * typeOfMaterial.defects_precent));
        }
    }
}
