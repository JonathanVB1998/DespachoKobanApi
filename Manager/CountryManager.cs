using Reservacion.Manager.IManager;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Repository;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Manager
{
    public class CountryManager : BaseManager<CountryDto, Country>, ICountryManager
    {
        public readonly ICountryRepository _countryRepository;

        public CountryManager(ICountryRepository repository) : base(repository)
        {
            _countryRepository = repository;
        }

        public override Country AddConvert(CountryDto viewModel)
        {
            return new Country()
            {
                CountryId = viewModel.CountryId,
                Name = viewModel.Name,
                IsActive = viewModel.IsActive,
                CreateDate = viewModel.CreateDate
            };
        }

        public override Country UpdatedConverter(CountryDto viewModel, Country entity)
        {
            entity.Name = viewModel.Name;
            entity.IsActive = viewModel.IsActive;

            return entity;
        }

        public override CountryDto SingleConverter(Country entity)
        {
            return new CountryDto()
            {
                Name = entity.Name,
                IsActive = entity.IsActive
            };
        }

        public override List<CountryDto> CollectionConverter(List<Country> entities)
        {
            return entities.Select(p => new CountryDto()
            {
                Name = p.Name,
                IsActive = p.IsActive
            }).ToList();
        }
    }
}