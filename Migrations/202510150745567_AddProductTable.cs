namespace Reservacion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProductTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.GameLevelComplete",
                c => new
                    {
                        GameLevelCompleteId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        GameMapId = c.Int(nullable: false),
                        TimeFinish = c.Time(nullable: false, precision: 7),
                    })
                .PrimaryKey(t => t.GameLevelCompleteId)
                .ForeignKey("dbo.GameMapKoban", t => t.GameMapId, cascadeDelete: true)
                .ForeignKey("dbo.UserKoban", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.GameMapId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.GameLevelComplete", "UserId", "dbo.UserKoban");
            DropForeignKey("dbo.GameLevelComplete", "GameMapId", "dbo.GameMapKoban");
            DropIndex("dbo.GameLevelComplete", new[] { "GameMapId" });
            DropIndex("dbo.GameLevelComplete", new[] { "UserId" });
            DropTable("dbo.GameLevelComplete");
        }
    }
}
