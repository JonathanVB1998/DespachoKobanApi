namespace Reservacion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMovimentGame : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.GameLevelMovement",
                c => new
                    {
                        GameLevelMovementId = c.Int(nullable: false),
                        GameMapId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        Movement = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.GameLevelMovementId)
                .ForeignKey("dbo.GameMapKoban", t => t.GameMapId, cascadeDelete: true)
                .ForeignKey("dbo.UserKoban", t => t.UserId, cascadeDelete: true)
                .Index(t => t.GameMapId)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.GameLevelMovement", "UserId", "dbo.UserKoban");
            DropForeignKey("dbo.GameLevelMovement", "GameMapId", "dbo.GameMapKoban");
            DropIndex("dbo.GameLevelMovement", new[] { "UserId" });
            DropIndex("dbo.GameLevelMovement", new[] { "GameMapId" });
            DropTable("dbo.GameLevelMovement");
        }
    }
}
