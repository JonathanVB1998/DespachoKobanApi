using Reservacion.Models;
using Reservacion.Models.Dto;
using Reservacion.Models.Request;
using Reservacion.Models.Tables;
using Reservacion.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static Reservacion.Models.Tables.ConfigKoban;

namespace Reservacion.Repository
{
    public class GameMapKobanRepository : BaseRepository<GameMapKoban>, IGameMapKobanRepository
    {
        protected readonly ReservationDbContext context;

        public GameMapKobanRepository(ReservationDbContext context) : base(context)
        {
            this.context = context;
        }

        public string getMapLevel(int level)
        {
            return _context.Set<GameMapKoban>().Where(m => m.LevelId == level).Select(m => m.Map).FirstOrDefault();
        }
        public List<Products> getProducts()
        {
            var products = _context.Set<Products>().ToList();

            return products;
        }

        public List<RecordKoban> getRecordKoban()
        {
            return _context.Set<RecordKoban>().ToList();
        }

        public int getTotalMaps()
        {
            return _context.Set<GameMapKoban>().Where(m => m.IsActive).Count();
        }

        public string getTimeGame()
        {
            return _context.Set<ConfigKoban>().Where(c => c.ConfigId == 1).Select(c => c.ValueConfig).FirstOrDefault();
        }

        public void MovementAdded(MovementAddedRequest movementAdded)
        {
            int GameMapId = _context.Set<GameMapKoban>().Where(g => g.LevelId == movementAdded.LevelId).Select(g => g.GameMapId).FirstOrDefault();

            var existingMovement = _context.Set<GameLevelMovement>().FirstOrDefault(g => g.UserId == movementAdded.UserId && g.GameMapId == GameMapId);

            if (existingMovement == null)
            {
                // No existe, agregamos nuevo registro
                var newMovement = new GameLevelMovement
                {
                    GameMapId = GameMapId,
                    UserId = movementAdded.UserId,
                    Movement = 1,
                    CreateDate = DateTime.UtcNow
                };

                _context.Set<GameLevelMovement>().Add(newMovement);
            }
            else
            {
                // Existe, actualizamos
                existingMovement.Movement += 1;
                existingMovement.CreateDate = DateTime.UtcNow;
                // No necesitas llamar a Update() en EF6
            }
            // Guardar cambios
            _context.SaveChanges();
        }

        public int userAdded(GamerRequest gamer)
        {

            // No existe, agregamos nuevo registro
            var newUser = new UserKoban
            {
                Name = gamer.Name,
                IsActive = true,
                CreateDate = DateTime.UtcNow
            };

            _context.Set<UserKoban>().Add(newUser);
            _context.SaveChanges();

            return newUser.UserId;
        }

        public void recordKoban(MovementAddedRequest record)
        {
            var user = _context.Set<UserKoban>().Where(g => g.UserId == record.UserId).FirstOrDefault();

            var existingMovement = _context.Set<GameLevelComplete>().Where(g => g.UserId == record.UserId);

            var existing = _context.Set<RecordKoban>().FirstOrDefault(g => g.UserId == record.UserId);

            if (existing == null)
            {
                // No existe, agregamos nuevo registro
                var newrecord = new RecordKoban
                {
                    UserId = user.UserId,
                    NameGamer = user.Name,
                    Point = existingMovement.Sum(g => g.Score),
                    time = DateTime.UtcNow
                };

                _context.Set<RecordKoban>().Add(newrecord);
            }
            // Guardar cambios
            _context.SaveChanges();
        }

        public int finishLevel(MovementAddedRequest finishLevel)
        {
            int GameMapId = _context.Set<GameMapKoban>().Where(g => g.LevelId == finishLevel.LevelId).Select(g => g.GameMapId).FirstOrDefault();
            int previousGameMapId = _context.Set<GameMapKoban>().Where(g => g.LevelId == (finishLevel.LevelId - 1)).Select(g => g.GameMapId).FirstOrDefault();

            var existingLevelComplete = _context.Set<GameLevelComplete>().FirstOrDefault(g => g.GameMapId == GameMapId && g.UserId == finishLevel.UserId);

            var existingMovement = _context.Set<GameLevelMovement>().FirstOrDefault(g => g.UserId == finishLevel.UserId && g.GameMapId == previousGameMapId);

            int movementsMade = existingMovement.Movement;  // movimientos reales del jugador
            int minMovements = 12;   // mínimo ideal para completar el nivel

            int pointsLevel = CalculateLevelPoints(movementsMade, minMovements);

            if (pointsLevel == 0) pointsLevel = 100;

            if (existingLevelComplete == null)
            {
                // No existe, agregamos nuevo registro
                var levelComplete = new GameLevelComplete
                {
                    GameMapId = GameMapId,
                    UserId = finishLevel.UserId,
                    TimeFinish = TimeSpan.ParseExact(finishLevel.Minutes, @"m\:ss", null),
                    Score = pointsLevel
                };

                _context.Set<GameLevelComplete>().Add(levelComplete);
            }
            else
            {
                // Existe, actualizamos
                existingLevelComplete.TimeFinish = TimeSpan.ParseExact(finishLevel.Minutes, @"m\:ss", null);
                // No necesitas llamar a Update() en EF6
            }
            // Guardar cambios
            _context.SaveChanges();

            return pointsLevel;
        }

        public int CalculateLevelPoints(int movementsMade, int minMovements)
        {
            // Obtener valor máximo de puntos desde ConfigKoban
            string scoreTotalStr = _context.Set<ConfigKoban>().Where(c => c.ConfigId == 2).Select(c => c.ValueConfig).FirstOrDefault();

            int scoreTotal;

            // Validar que se pueda convertir a int
            if (!int.TryParse(scoreTotalStr, out scoreTotal))
            {
                scoreTotal = 1000; // Valor por defecto si no se puede convertir
            }

            // Calcular puntos basados únicamente en eficiencia de movimientos
            double movementPoints = Math.Max(0, scoreTotal * ((double)minMovements / movementsMade));

            // Retornar como int redondeado
            return (int)Math.Round(movementPoints);
        }


        public void resetMovements(MovementAddedRequest movementAdded)
        {
            var movementToDelete = _context.Set<GameLevelMovement>().Where(m => m.UserId == movementAdded.UserId);

            // Guardar cambios
            if (movementToDelete != null)
            {
                _context.Set<GameLevelMovement>().RemoveRange(movementToDelete);
                _context.SaveChanges();
            }
        }

        public void resetLevelComplete(MovementAddedRequest movementAdded)
        {
            var levelCompleteToDelete = _context.Set<GameLevelComplete>().Where(m => m.UserId == movementAdded.UserId);

            // Guardar cambios
            if (levelCompleteToDelete != null)
            {
                _context.Set<GameLevelComplete>().RemoveRange(levelCompleteToDelete);
                _context.SaveChanges();
            }
        }
    }
}