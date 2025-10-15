namespace Reservacion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Incremental_TablaMovimientos : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.GameLevelMovement");
            AlterColumn("dbo.GameLevelMovement", "GameLevelMovementId", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.GameLevelMovement", "GameLevelMovementId");
        }
        
        public override void Down()
        {
            DropPrimaryKey("dbo.GameLevelMovement");
            AlterColumn("dbo.GameLevelMovement", "GameLevelMovementId", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.GameLevelMovement", "GameLevelMovementId");
        }
    }
}
