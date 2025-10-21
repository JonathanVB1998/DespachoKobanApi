using Reservacion.Filters;
using Reservacion.Manager.IManager;
using Reservacion.Models;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;
using Reservacion.Models.Request;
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
    [RoutePrefix("api/gamemapkoban")]
    public class GameMapKobanController : BaseController<GameMapKobanDto, GameMapKoban, GameMapKobanFilters>
    {
        public IGameMapKobanManager _manager;

        public GameMapKobanController(IGameMapKobanManager manager) : base(manager)
        {
            _manager = manager;
        }

        [HttpPost]
        [Route("add")]
        public override IHttpActionResult Add([FromBody] GameMapKobanDto state) => base.Add(state);

        [HttpDelete]
        [Route("delete")]
        public override IHttpActionResult Delete(int id) => base.Delete(id);

        [HttpPost]
        [Route("all")]
        public IHttpActionResult GetAll(GameMapKobanFilter entityFilters) => base.GetAll(entityFilters.PagingParameter, entityFilters.EntityFilter);

        [HttpGet]
        [Route("byId")]
        public override IHttpActionResult GetById(int id) => base.GetById(id);

        [HttpPatch]
        [Route("update")]
        public override IHttpActionResult Update(int id, [FromBody] GameMapKobanDto state) => base.Update(id, state);

        [HttpPost]
        [Route("getMapLevel")]
        public IHttpActionResult getMapLevel(GameMapRequest gameMap)
        {
            try
            {
                return Ok(new GenericResponse
                {
                    Data = _manager.getMapLevel(gameMap.Level)
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getProducts")]
        public IHttpActionResult getProducts()
        {
            try
            {
                return Ok(new GenericResponse
                {
                    Data = _manager.getProducts()
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getTotalMaps")]
        public IHttpActionResult getTotalMaps()
        {
            try
            {
                return Ok(new GenericResponse
                {
                    Data = _manager.getTotalMaps()
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getRecordKoban")]
        public IHttpActionResult getRecordKoban()
        {
            try
            {
                return Ok(new GenericResponse
                {
                    Data = _manager.getRecordKoban()
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getTimeGame")]
        public IHttpActionResult getTimeGame()
        {
            try
            {
                return Ok(new GenericResponse
                {
                    Data = _manager.getTimeGame()
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("movementAdded")]
        public IHttpActionResult MovementAdded(MovementAddedRequest movementAdded)
        {
            try
            {
                _manager.MovementAdded(movementAdded);

                return Ok(new GenericResponse
                {
                    Data = 1
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("userAdded")]
        public IHttpActionResult userAdded(GamerRequest gamer)
        {
            try
            {
                return Ok(new GenericResponse
                {
                    Data = _manager.userAdded(gamer)
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("recordKoban")]
        public IHttpActionResult recordKoban(MovementAddedRequest record)
        {
            try
            {
                _manager.recordKoban(record);

                return Ok(new GenericResponse
                {
                    Data = 1
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("finishLevel")]
        public IHttpActionResult finishLevel(MovementAddedRequest finishLevel)
        {
            try
            {
                

                return Ok(new GenericResponse
                {
                    Data = _manager.finishLevel(finishLevel)
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("resetMovements")]
        public IHttpActionResult resetMovements(MovementAddedRequest movementAdded)
        {
            try
            {
                _manager.resetMovements(movementAdded);

                return Ok(new GenericResponse
                {
                    Data = 1
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("resetLevelComplete")]
        public IHttpActionResult resetLevelComplete(MovementAddedRequest movementAdded)
        {
            try
            {
                _manager.resetLevelComplete(movementAdded);

                return Ok(new GenericResponse
                {
                    Data = 1
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }
}