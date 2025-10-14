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
    public class TypeRoomManager : BaseManager<TypeRoomDto, TypeRoom>, ITypeRoomManager
    {
        public readonly ITypeRoomRepository _typeRoomRepository;

        public TypeRoomManager(ITypeRoomRepository repository) : base(repository)
        {
            _typeRoomRepository = repository;
        }

        public override TypeRoom AddConvert(TypeRoomDto viewModel)
        {
            return new TypeRoom()
            {
                TypeRoomId = viewModel.TypeRoomId,
                Name = viewModel.Name,
                IsActive = viewModel.IsActive,
                CreateDate = viewModel.CreateDate
            };
        }

        public override TypeRoom UpdatedConverter(TypeRoomDto viewModel, TypeRoom entity)
        {
            entity.Name = viewModel.Name;
            entity.IsActive = viewModel.IsActive;

            return entity;
        }

        public override TypeRoomDto SingleConverter(TypeRoom entity)
        {
            return new TypeRoomDto()
            {
                Name = entity.Name,
                IsActive = entity.IsActive
            };
        }

        public override List<TypeRoomDto> CollectionConverter(List<TypeRoom> entities)
        {
            return entities.Select(p => new TypeRoomDto()
            {
                Name = p.Name,
                IsActive = p.IsActive
            }).ToList();
        }

        public List<TypeRoom> GetTypeRoom()
        {
            return _typeRoomRepository.GetTypeRoom();
        }
    }
}