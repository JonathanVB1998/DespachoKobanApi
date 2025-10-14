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
    public class CityManager : BaseManager<CityDto, City>, ICityManager
    {
        public readonly ICityRepository _cityRepository;

        public CityManager(ICityRepository repository) : base(repository)
        {
            _cityRepository = repository;
        }

        public override City AddConvert(CityDto viewModel)
        {
            return new City()
            {
                CityId = viewModel.CityId,
                StateId = viewModel.StateId,
                Name = viewModel.Name,
                IsActive = viewModel.IsActive,
                CreateDate = viewModel.CreateDate
            };
        }

        public override City UpdatedConverter(CityDto viewModel, City entity)
        {
            entity.Name = viewModel.Name;
            entity.IsActive = viewModel.IsActive;

            return entity;
        }

        public override CityDto SingleConverter(City entity)
        {
            return new CityDto()
            {
                Name = entity.Name,
                IsActive = entity.IsActive
            };
        }

        public override List<CityDto> CollectionConverter(List<City> entities)
        {
            return entities.Select(p => new CityDto()
            {
                Name = p.Name,
                IsActive = p.IsActive
            }).ToList();
        }
    }
}