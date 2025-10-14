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
    public class AddressManager : BaseManager<AddressDto, Address>, IAddressManager
    {
        public readonly IAddressRepository _addressRepository;

        public AddressManager(IAddressRepository repository) : base(repository)
        {
            _addressRepository = repository;
        }

        public override Address AddConvert(AddressDto viewModel)
        {
            return new Address()
            {
                ClientId = viewModel.ClientId,
                Street = viewModel.Street,
                NumberInt = viewModel.NumberInt,
                NumberExt = viewModel.NumberExt,
                ZipCode = viewModel.ZipCode,
                CityId = viewModel.CityId
            };
        }

        public override Address UpdatedConverter(AddressDto viewModel, Address entity)
        {
            entity.Street = viewModel.Street;
            entity.NumberInt = viewModel.NumberInt;
            entity.NumberExt = viewModel.NumberExt;
            entity.ZipCode = viewModel.ZipCode;
            entity.CityId = viewModel.CityId;

            return entity;
        }

        public override AddressDto SingleConverter(Address entity)
        {
            return new AddressDto()
            {
                Street = entity.Street,
                NumberInt = entity.NumberInt,
                NumberExt = entity.NumberExt,
                ZipCode = entity.ZipCode,
                CityId = entity.CityId
            };
        }

        public override List<AddressDto> CollectionConverter(List<Address> entities)
        {
            return entities.Select(p => new AddressDto()
            {
                Street = p.Street,
                NumberInt = p.NumberInt,
                NumberExt = p.NumberExt,
                ZipCode = p.ZipCode,
                CityId = p.CityId
            }).ToList();
        }
    }
}