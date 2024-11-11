using System.Collections.Concurrent;
using AutoMapper;

namespace MedExchange.ADP.Concerete.Services
{
    public interface ICachedMapperService
    {
        /// <summary>
        /// Gets or creates a cached IMapper instance for a specific mapping configuration.
        /// For static mappings (e.g., Product -> StripeProductData), use this method.
        /// </summary>
        IMapper GetMapper<TKey>(TKey key, Action<IMapperConfigurationExpression> configure);

        /// <summary>
        /// Get or creates a cached IMapper instance for dynamic type mappings.
        /// For dynamic mappings (e.g., data.GetType() -> typeof(TOutput)), use this method.
        /// </summary>
        IMapper GetDynamicMapper(Type sourceType, Type destinationType, Action<IMapperConfigurationExpression> configure = null);

        ///<summary>
        /// Gets a pre-configured mapper for common Stripe mappings.
        ///</summary>
        IMapper GetStripeMapper();

    }

    public class CachedMapperService : ICachedMapperService
    {
        private readonly ConcurrentDictionary<string, IMapper> _mapperCache = new();
        private readonly ConcurrentDictionary<string, MapperConfiguration> _configCache = new();
        private readonly object _stripeMapperLock = new object();
        private IMapper _stripeMapper;

        public IMapper GetMapper<TKey>(TKey key, Action<IMapperConfigurationExpression> configure)
        {
            var cacheKey = $"{typeof(TKey).FullName}_{key}";

            return _mapperCache.GetOrAdd(cacheKey, _ =>
            {
                var config = _configCache.GetOrAdd(cacheKey, _ =>
                {
                    var mapperConfig = new MapperConfiguration(configure);
                    mapperConfig.AssertConfigurationIsValid();
                    return mapperConfig;
                });

                return new Mapper(config);
            });
        }

        public IMapper GetDynamicMapper(Type sourceType, Type destinationType, Action<IMapperConfigurationExpression> configure = null)
        {
            var cacheKey = $"Dynamic_{sourceType.FullName}_{destinationType.FullName}";

            return _mapperCache.GetOrAdd(cacheKey, _ =>
            {
                var config = _configCache.GetOrAdd(cacheKey, _ =>
                {
                    var mapperConfig = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap(sourceType, destinationType);
                        configure?.Invoke(cfg);
                    });
                    mapperConfig.AssertConfigurationIsValid();
                    return mapperConfig;
                });

                return new Mapper(config);
            });
        }

        public IMapper GetStripeMapper()
        {
            if (_stripeMapper == null)
            {
                lock (_stripeMapperLock)
                {
                    if (_stripeMapper == null)
                    {
                        var config = new MapperConfiguration(cfg =>
                        {
                            // Common Stripe mappings used across adapters
                            cfg.CreateMap<Stripe.Product, MedExchange.ADP.Models.OutputDtos.StripeProductData>();
                            cfg.CreateMap<Stripe.Price, MedExchange.ADP.Models.OutputDtos.StripePriceData>();
                            cfg.CreateMap<Stripe.Customer, MedExchange.ADP.Models.OutputDtos.StripeCustomerData>();
                            cfg.CreateMap<Stripe.PaymentMethod, MedExchange.ADP.Models.OutputDtos.PaymentMethodData>();
                            cfg.CreateMap<Stripe.PaymentMethodCard, MedExchange.ADP.Models.OutputDtos.PaymentMethodCardData>();
                            cfg.CreateMap<Stripe.Checkout.LineItem, MedExchange.ADP.Models.OutputDtos.LineItemData>()
                                .ForMember(dest => dest.PriceLineItem, opt => opt.MapFrom(src => src.Price));
                            cfg.CreateMap<Stripe.Price, MedExchange.ADP.Models.OutputDtos.PriceLineItemData>();
                        });

                        config.AssertConfigurationIsValid();
                        _stripeMapper = new Mapper(config);
                    }
                }
            }

            return _stripeMapper;
        }
    }
}
