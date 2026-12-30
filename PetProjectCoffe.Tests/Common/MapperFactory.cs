using Application.Mappings;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetProjectCoffe.Tests.Common
{
    public static class MapperFactory
    {
        public static IMapper Create()
        {
            var assembly = typeof(UserProfile).Assembly;

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddMaps(assembly);
            }, NullLoggerFactory.Instance);

            config.AssertConfigurationIsValid();

            return config.CreateMapper();
        }
    }
}
