using Reservacion.Filters;
using Reservacion.Helpers;
using Reservacion.Manager.IManager;
using Reservacion.Models;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Models.Request;
using System;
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
    [RoutePrefix("api/roomcatalog")]
    public class RoomCatalogController : BaseController<RoomCatalogDto, RoomCatalog, RoomCatalogFilters>
    {
        public IRoomCatalogManager _manager;

        public RoomCatalogController(IRoomCatalogManager manager) : base(manager)
        {
            _manager = manager;
        }

        [HttpPost]
        [Route("add")]
        public override IHttpActionResult Add([FromBody] RoomCatalogDto state) => base.Add(state);

        [HttpDelete]
        [Route("delete")]
        public override IHttpActionResult Delete(int id) => base.Delete(id);

        [HttpPost]
        [Route("all")]
        public IHttpActionResult GetAll(RoomCatalogFilter entityFilters) => base.GetAll(entityFilters.PagingParameter, entityFilters.EntityFilter);

        [HttpGet]
        [Route("byId")]
        public override IHttpActionResult GetById(int id) => base.GetById(id);

        [HttpPatch]
        [Route("update")]
        public override IHttpActionResult Update(int id, [FromBody] RoomCatalogDto state) => base.Update(id, state);

        [HttpGet]
        [Route("getTypeRoom")]
        public IHttpActionResult GetTypeRoom()
        {
            try
            {
                var lstTypeRoom = _manager.getTypeRoom();

                return Ok(new GenericResponse
                {
                    Error = false,
                    Message = "Se obtuvo los datos de forma correcta",
                    Data = lstTypeRoom
                });

            }catch(GenericErrorException ex)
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
        [Route("getRoom")]
        public IHttpActionResult GetRoom(DateTime? dateEnd, DateTime? dateStart, int typeRoom, int numberOfPeople)
        {
            try
            {
                var lstTypeRoom = _manager.GetRoom(dateEnd, dateStart, typeRoom, numberOfPeople);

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
        [Route("getClient")]
        public IHttpActionResult GetClient()
        {
            try
            {
                var lstTypeRoom = _manager.GetClient();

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

        [HttpPost]
        [Route("addReservation")]
        public IHttpActionResult AddReservation(ReservationRequest reservation)
        {
            try
            {
                _manager.AddReservation(reservation);

                return Ok(new GenericResponse
                {
                    Error = false,
                    Message = "Se registro coorectamente la Reservacion",
                    Data = 1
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