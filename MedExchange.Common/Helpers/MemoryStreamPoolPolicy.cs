using Microsoft.Extensions.ObjectPool;

namespace MedExchange.Common.Helpers
{
    public class MemoryStreamPoolPolicy : IPooledObjectPolicy<MemoryStream>
    {
        private const int DefaultCapacity = 1024 * 1024;
        public MemoryStream Create()
        {
            return new MemoryStream(DefaultCapacity);
        }

        public bool Return(MemoryStream obj)
        {
            if (obj == null)
                return false;

            obj.Position = 0;
            obj.SetLength(0);
            obj.Capacity = DefaultCapacity;

            return true;
        }
    }
}
