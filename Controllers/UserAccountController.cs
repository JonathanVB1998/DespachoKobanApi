using Reservacion.Filters;
using Reservacion.Helpers;
using Reservacion.Manager.IManager;
using Reservacion.Models;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using System.Collections.Generic;
using System.Web.Http;
using HttpDeleteAttribute = System.Web.Http.HttpDeleteAttribute;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPatchAttribute = System.Web.Http.HttpPatchAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;

namespace Reservacion.Controllers
{
    /// <summary>
    /// Controller to access the country entity
    /// </summary>
    [RoutePrefix("api/user-account")]
    public class UserAccountController : BaseController<UserAccountDto,UserAccount, UserAccountFilters>
    {
        public IUserAccountManager _manager;

        public UserAccountController(IUserAccountManager manager) : base(manager)
        {
            _manager = manager;
        }

        [HttpPost]
        [Route("add")]
        public override IHttpActionResult Add([FromBody] UserAccountDto state) => base.Add(state);

        [HttpDelete]
        [Route("delete")]
        public override IHttpActionResult Delete(int id) => base.Delete(id);

        [HttpPost]
        [Route("all")]
        public IHttpActionResult GetAll(UserAccountFilter entityFilters) => base.GetAll(entityFilters.PagingParameter, entityFilters.EntityFilter);

        [HttpGet]
        [Route("byId")]
        public override IHttpActionResult GetById(int id) => base.GetById(id);

        [HttpPatch]
        [Route("update")]
        public override IHttpActionResult Update(int id, [FromBody] UserAccountDto state) => base.Update(id, state);

        [HttpGet]
        [Route("getUserAccount")]
        public IHttpActionResult GetUserAccount(string email, string password)
        {
            try
            {
                List<UserAccountDto> lstTypeRoom = _manager.GetUserAccount(email, password);

                return Ok(new GenericResponse
                {
                    Error = false,
                    Message = "Se obtuvo los datos de forma correcta",
                    Data = lstTypeRoom
                });
            }
            catch (GenericErrorException ex)
            {
                return Content(ex.StatusCode, new GenericResponse
                {
                    Error = true,
                    Message = ex.Message,
                    Data = new GenericErrorResponse
                    {
                        ErrorType = ex.GenericError.ErrorMessageId,
                        ErrorName = ex.GenericError.ErrorName,
                        ErrorMessage = ex.GenericError.Description,
                    }
                });
            }
        }
    }
}