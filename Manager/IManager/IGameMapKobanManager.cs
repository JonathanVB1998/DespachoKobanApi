using Reservacion.Models.Dto;
using Reservacion.Models.Request;
using Reservacion.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Manager.IManager
{
    public interface IGameMapKobanManager : IBaseManager<GameMapKobanDto, GameMapKoban>
    {
        string getMapLevel(int level);
        List<Products> getProducts();
        int getTotalMaps();
        List<RecordKobanDto> getRecordKoban();
        string getTimeGame();
        void MovementAdded(MovementAddedRequest movementAdded);
        int  userAdded(GamerRequest gamer);
        void recordKoban(MovementAddedRequest record);
        int finishLevel(MovementAddedRequest finishLevel);
        void resetMovements(MovementAddedRequest movementAdded);
        void resetLevelComplete(MovementAddedRequest movementAdded);
    }
}