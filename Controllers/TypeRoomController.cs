using Reservacion.Filters;
using Reservacion.Helpers;
using Reservacion.Manager.IManager;
using Reservacion.Models;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using System.Collections.Generic;
using System.Web.Helpers;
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
    [RoutePrefix("api/typeroom")]
    public class TypeRoomController : BaseController<TypeRoomDto, TypeRoom, TypeRoomFilters>
    {
        public ITypeRoomManager _manager;

        public TypeRoomController(ITypeRoomManager manager) : base(manager)
        {
            _manager = manager;
        }

        [HttpPost]
        [Route("add")]
        public override IHttpActionResult Add([FromBody] TypeRoomDto state) => base.Add(state);

        [HttpDelete]
        [Route("delete")]
        public override IHttpActionResult Delete(int id) => base.Delete(id);

        [HttpPost]
        [Route("all")]
        public IHttpActionResult GetAll(TypeRoomFilter entityFilters) => base.GetAll(entityFilters.PagingParameter, entityFilters.EntityFilter);

        [HttpGet]
        [Route("byId")]
        public override IHttpActionResult GetById(int id) => base.GetById(id);

        [HttpPatch]
        [Route("update")]
        public override IHttpActionResult Update(int id, [FromBody] TypeRoomDto state) => base.Update(id, state);

        [HttpGet]
        [Route("getTypeRoom")]
        public IHttpActionResult GetTpeRoom()
        {
            try
            {
                List<TypeRoom> lstTypeRoom = _manager.GetTypeRoom();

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

        [HttpGet]
        [Route("getUserStatusReservation")]
        public IHttpActionResult GetUserStatusReservation()
        {
            try
            {
                List<TypeRoom> lstTypeRoom = _manager.GetTypeRoom();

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