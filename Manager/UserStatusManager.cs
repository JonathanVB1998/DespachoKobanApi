using Reservacion.Manager.IManager;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Manager
{
    public class UserStatusManager : BaseManager<UserStatusDto, UserStatus>, IUserStatusManager
    {
        public readonly IUserStatusRepository _rolRepository;

        public UserStatusManager(IUserStatusRepository repository) : base(repository)
        {
            _rolRepository = repository;
        }

        public override UserStatus AddConvert(UserStatusDto viewModel)
        {
            return new UserStatus()
            {
                UserStatusId = viewModel.UserStatusId,
                Name = viewModel.Name,
                IsActive = viewModel.IsActive,
                CreateDate = viewModel.CreateDate
            };
        }

        public override UserStatus UpdatedConverter(UserStatusDto viewModel, UserStatus entity)
        {
            entity.Name = viewModel.Name;
            entity.IsActive = viewModel.IsActive;
            entity.CreateDate = viewModel.CreateDate;

            return entity;
        }

        public override UserStatusDto SingleConverter(UserStatus entity)
        {
            return new UserStatusDto()
            {
                Name = entity.Name,
                IsActive = entity.IsActive
            };
        }

        public override List<UserStatusDto> CollectionConverter(List<UserStatus> entities)
        {
            return entities.Select(p => new UserStatusDto()
            {
                Name = p.Name,
                IsActive = p.IsActive
            }).ToList();
        }
    }
}