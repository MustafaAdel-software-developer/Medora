using System.Collections.Concurrent;

namespace MedExchange.BAL.Domains.StripeTransactions.Dictionaries
{
    public class RequestStateServiceDictionary
    {
        private readonly ConcurrentDictionary<string, StripeTransactionDataDto> _stateDictionary = new();   

        public void SetState(string key, StripeTransactionDataDto state)
        {
            _stateDictionary[key] = state;
        }

        public bool TryGetState(string key, out StripeTransactionDataDto state)
        {
            return _stateDictionary.TryGetValue(key, out state);
        }

        public void RemoveState(string key)
        {
            _stateDictionary.TryRemove(key, out _);
        }

        public void UpdateState(string key, StripeTransactionDataDto state)
        {
            _stateDictionary.AddOrUpdate(key, state, (k, v) => state);
        }
    }
}