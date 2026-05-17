using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalcPro.Interfaces
{
    // Интерфейс для расчёта стоимости материалов
    public interface ICostable
    {
        double CalculateMaterialCost(double pricePerUnit);
    }
}