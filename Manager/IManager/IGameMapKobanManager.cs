using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Reservacion.Models.Dto;
using Reservacion.Models.Tables;

namespace Reservacion.Manager.IManager
{
    public interface IGameMapKobanManager : IBaseManager<GameMapKobanDto, GameMapKoban>
    {
        string getMapLevel(int level);
        int getTotalMaps();
        string getTimeGame();
    }
}