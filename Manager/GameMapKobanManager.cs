using Reservacion.Manager.IManager;
using Reservacion.Models.Dto;
using Reservacion.Models.Request;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Manager
{
    public class GameMapKobanManager : BaseManager<GameMapKobanDto, GameMapKoban>, IGameMapKobanManager
    {
        public readonly IGameMapKobanRepository _gameMapKobanRepository;

        public GameMapKobanManager(IGameMapKobanRepository repository) : base(repository)
        {
            _gameMapKobanRepository = repository;
        }

        public override GameMapKoban AddConvert(GameMapKobanDto viewModel)
        {
            return new GameMapKoban()
            {
                GameMapId = viewModel.GameMapId,
                LevelId = viewModel.LevelId,
                Map = viewModel.Map,
                IsActive = viewModel.IsActive
            };
        }

        public override GameMapKoban UpdatedConverter(GameMapKobanDto viewModel, GameMapKoban entity)
        {
            entity.Map = viewModel.Map;
            entity.IsActive = viewModel.IsActive;

            return entity;
        }

        public override GameMapKobanDto SingleConverter(GameMapKoban entity)
        {
            return new GameMapKobanDto()
            {
                Map = entity.Map,
                IsActive = entity.IsActive
            };
        }

        public override List<GameMapKobanDto> CollectionConverter(List<GameMapKoban> entities)
        {
            return entities.Select(p => new GameMapKobanDto()
            {
                Map = p.Map,
                IsActive = p.IsActive
            }).ToList();
        }

        public string getMapLevel(int level)
        {
            return _gameMapKobanRepository.getMapLevel(level);
        }

        public List<Products> getProducts()
        {
            return _gameMapKobanRepository.getProducts();
        }

        public int getTotalMaps()
        {
            return _gameMapKobanRepository.getTotalMaps();
        }
       
        public string getTimeGame()
        {
            return _gameMapKobanRepository.getTimeGame();
        }
        public List<RecordKobanDto> getRecordKoban()
        {
            var records = _gameMapKobanRepository.getRecordKoban();
            var dtos = records.Select(r => new RecordKobanDto()
            {
                RecordId = r.RecordId,
                UserId = r.UserId,
                NameGamer = r.NameGamer,
                Point = r.Point,
                time = r.time
            }).ToList();

            return dtos;
        }

        public void MovementAdded(MovementAddedRequest movementAdded)
        {
            _gameMapKobanRepository.MovementAdded(movementAdded);
        }
        
        public int userAdded(GamerRequest gamer)
        {
            return _gameMapKobanRepository.userAdded(gamer);
        }
       
        public void recordKoban(MovementAddedRequest record)
        {
            _gameMapKobanRepository.recordKoban(record);
        }

        public int finishLevel(MovementAddedRequest finishLevel)
        {
            return _gameMapKobanRepository.finishLevel(finishLevel);
        }

        public void resetMovements(MovementAddedRequest movementAdded)
        {
            _gameMapKobanRepository.resetMovements(movementAdded);
        }

        public void resetLevelComplete(MovementAddedRequest movementAdded)
        {
            _gameMapKobanRepository.resetLevelComplete(movementAdded);
        }
    }
}