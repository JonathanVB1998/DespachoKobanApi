namespace Reservacion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPuntuajeNivelCompletado : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.GameLevelComplete", "Score", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.GameLevelComplete", "Score");
        }
    }
}
