using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Footlocker.Logistics.Allocation.BI_Extracts
{
    public class ServiceLocator
    {
        private IDictionary<string, object> registeredTypes = new Dictionary<string, object>();

        public void Register<T>(string ServiceName, T obj)
        {
            registeredTypes.Add(ServiceName, obj);
        }

        public T Locate<T>(string ServiceName)
        {
            return (T)registeredTypes[ServiceName];
        }
    }
}
