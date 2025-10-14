using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Reservacion.Helpers;
using Reservacion.Manager.IManager;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using Reservacion.Models.Enums;
using System.Net;
namespace Reservacion.Manager
{
    public class UserAccountManager : BaseManager<UserAccountDto, UserAccount>, IUserAccountManager
    {
        public readonly IUserAccountRepository _userAccountRepository;
        private readonly ErrorGenerator _errorGenerator;

        public UserAccountManager(IUserAccountRepository repository, ErrorGenerator errorGenerator) : base(repository)
        {
            _userAccountRepository = repository;
            _errorGenerator = errorGenerator;
        }

        public override UserAccount AddConvert(UserAccountDto viewModel)
        {
            return new UserAccount()
            {
                Name = viewModel.Name,
                Email = viewModel.Email,
                Paswoord = viewModel.Paswoord,
                RolId = viewModel.RolId,
                CreateDate = viewModel.CreateDate,
                UpdateDate = viewModel.UpdateDate,
                UserStatusId = viewModel.UserStatusId
            };
        }

        public override UserAccount UpdatedConverter(UserAccountDto viewModel, UserAccount entity)
        {
            entity.Name = viewModel.Name;
            entity.Email = viewModel.Email;
            entity.Paswoord = viewModel.Paswoord;
            entity.RolId = viewModel.RolId;
            entity.UpdateDate = viewModel.UpdateDate;
            entity.UserStatusId = viewModel.UserStatusId;

            return entity;
        }

        public override UserAccountDto SingleConverter(UserAccount entity)
        {
            return new UserAccountDto()
            {
                Name = entity.Name,
                Email = entity.Email
            };
        }

        public override List<UserAccountDto> CollectionConverter(List<UserAccount> entities)
        {
            return entities.Select(p => new UserAccountDto()
            {
                Name = p.Name,
                Email = p.Email,
                RolId= p.RolId,
                CreateDate = p.CreateDate,
                UpdateDate = p.UpdateDate,
                UserStatusId= p.UserStatusId

            }).ToList();
        }

        public List<UserAccountDto> GetUserAccount(string email, string password)
        {
            List<UserAccountDto> lstUserAccount = _userAccountRepository.GetUserAccount(email, password).Select(p => new UserAccountDto()
            {
                UserId = p.UserId,
                Name = p.Name,
                Email = p.Email,
                RolId = p.RolId
            }).ToList();

            if (lstUserAccount.Count() == 0)
                throw _errorGenerator.GenerateGenericErrorException(ErrorMessagesEnum.ErrorMessageValues.IncorrectUser, HttpStatusCode.NotFound);

            return lstUserAccount;
        }
    }
}