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
    public class StateManager : BaseManager<StateDto, State>, IStateManager
    {
        public readonly IStateRepository _stateRepository;

        public StateManager(IStateRepository repository) : base(repository)
        {
            _stateRepository = repository;
        }

        public override State AddConvert(StateDto viewModel)
        {
            return new State()
            {
                StateId = viewModel.StateId,
                CountryId = viewModel.CountryId,
                Name = viewModel.Name,
                IsActive = viewModel.IsActive,
                CreateDate = viewModel.CreateDate
            };
        }

        public override State UpdatedConverter(StateDto viewModel, State entity)
        {
            entity.Name = viewModel.Name;
            entity.IsActive = viewModel.IsActive;
            entity.CreateDate = viewModel.CreateDate;

            return entity;
        }

        public override StateDto SingleConverter(State entity)
        {
            return new StateDto()
            {
                Name = entity.Name,
                IsActive = entity.IsActive
            };
        }

        public override List<StateDto> CollectionConverter(List<State> entities)
        {
            return entities.Select(p => new StateDto()
            {
                Name = p.Name,
                IsActive = p.IsActive
            }).ToList();
        }
    }
}