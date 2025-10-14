using Reservacion.Filters;
using Reservacion.Helpers;
using Reservacion.Manager.IManager;
using Reservacion.Models;
using Reservacion.Models.Dto;
using Reservacion.Models.Request;
using Reservacion.Models.Response;
using Reservacion.Models.Tables;
using System;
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
    [RoutePrefix("api/reservation")]
    public class ReservationController : BaseController<ReservationDto, Reservation, ReservationFilters>
    {
        public IReservationManager _manager;

        public ReservationController(IReservationManager manager) : base(manager)
        {
            _manager = manager;
        }

        [HttpPost]
        [Route("add")]
        public override IHttpActionResult Add([FromBody] ReservationDto state) => base.Add(state);

        [HttpDelete]
        [Route("delete")]
        public override IHttpActionResult Delete(int id) => base.Delete(id);

        [HttpPost]
        [Route("all")]
        public IHttpActionResult GetAll(ReservationFilter entityFilters) => base.GetAll(entityFilters.PagingParameter, entityFilters.EntityFilter);

        [HttpGet]
        [Route("byId")]
        public override IHttpActionResult GetById(int id) => base.GetById(id);

        [HttpPatch]
        [Route("update")]
        public override IHttpActionResult Update(int id, [FromBody] ReservationDto state) => base.Update(id, state);

        [HttpGet]
        [Route("getUserStatusReservation")]
        public IHttpActionResult GetUserStatusReservation()
        {
            try
            {
                List<StatusReservation> lstStatusReservation = _manager.GetUserStatusReservation();
                return Ok(new GenericResponse
                {
                    Data = lstStatusReservation
                });
            }catch(Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getPaymentMethod")]
        public IHttpActionResult GetPaymentMethod()
        {
            try
            {
                List<PaymentMethod> lstPaymentMethod = _manager.GetPaymentMethod();
                return Ok(new GenericResponse
                {
                    Data = lstPaymentMethod
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getReservation")]
        public IHttpActionResult GetReservation(DateTime? dateEnd = null, DateTime? dateStart = null, int cmbStatusReservation = -1, int cmbTypeRoom = -1, string txtClient = "")
        {
            try
            {
                List<ReservationResponse> lstPaymentMethod = _manager.GetReservation(dateEnd, dateStart, cmbStatusReservation, cmbTypeRoom, txtClient);
                return Ok(new GenericResponse
                {
                    Data = lstPaymentMethod
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpDelete]
        [Route("deleteReservation")]
        public IHttpActionResult DeleteReservation(int reservationId)
        {
            try
            {
                int statusReservation = _manager.DeleteReservation(reservationId);

                return Ok(new GenericResponse
                {
                    Data = statusReservation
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
        [HttpPatch]
        [Route("updateReservation")]
        public IHttpActionResult UpdateReservation(ReservationRequest reservation)
        {
            try
            {
                int updateReservation = _manager.UpdateReservation(reservation);

                return Ok(new GenericResponse
                {
                    Data = updateReservation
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