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
    public class ClientManager : BaseManager<ClientDto, Client>, IClientManager
    {
        public readonly IClientRepository _clientRepository;

        public ClientManager(IClientRepository repository) : base(repository)
        {
            _clientRepository = repository;
        }

        public override Client AddConvert(ClientDto viewModel)
        {
            return new Client()
            {
                UserId = viewModel.UserId,
                Name = viewModel.Name,
                LastName = viewModel.LastName,
                Phone = viewModel.Phone
            };
        }

        public override Client UpdatedConverter(ClientDto viewModel, Client entity)
        {
            entity.Name = viewModel.Name;
            entity.LastName = viewModel.LastName;
            entity.Phone = viewModel.Phone;

            return entity;
        }

        public override ClientDto SingleConverter(Client entity)
        {
            return new ClientDto()
            {
                Name = entity.Name,
                LastName = entity.LastName,
                Phone = entity.Phone
            };
        }

        public override List<ClientDto> CollectionConverter(List<Client> entities)
        {
            return entities.Select(p => new ClientDto()
            {
                Name = p.Name,
                LastName = p.LastName,
                Phone = p.Phone

            }).ToList();
        }
    }
}