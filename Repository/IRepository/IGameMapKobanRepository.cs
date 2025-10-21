using Reservacion.Models.Request;
using Reservacion.Models.Tables;
using Reservacion.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Repository.IRepository
{
    public interface IGameMapKobanRepository : IBaseRepository<GameMapKoban>
    {
        string getMapLevel(int level);
        List<Products> getProducts();
        int getTotalMaps();
        string getTimeGame();
        List<RecordKoban> getRecordKoban();
        void MovementAdded(MovementAddedRequest movementAdded);
        int userAdded(GamerRequest gamer);
        void recordKoban(MovementAddedRequest record);
        int finishLevel(MovementAddedRequest finishLevel);
        void resetMovements(MovementAddedRequest movementAdded);
        void resetLevelComplete(MovementAddedRequest movementAdded);
    }
}