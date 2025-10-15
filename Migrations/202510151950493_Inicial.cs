namespace Reservacion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ConfigKoban",
                c => new
                    {
                        ConfigId = c.Int(nullable: false),
                        ValueConfig = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ConfigId);
            
            CreateTable(
                "dbo.ErrorMessage",
                c => new
                    {
                        ErrorMessageId = c.Int(nullable: false),
                        Description = c.String(),
                        ErrorName = c.String(),
                    })
                .PrimaryKey(t => t.ErrorMessageId);
            
            CreateTable(
                "dbo.GameLevelComplete",
                c => new
                    {
                        GameLevelCompleteId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        GameMapId = c.Int(nullable: false),
                        TimeFinish = c.Time(nullable: false, precision: 7),
                        Score = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.GameLevelCompleteId)
                .ForeignKey("dbo.GameMapKoban", t => t.GameMapId, cascadeDelete: true)
                .ForeignKey("dbo.UserKoban", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.GameMapId);
            
            CreateTable(
                "dbo.GameMapKoban",
                c => new
                    {
                        GameMapId = c.Int(nullable: false),
                        LevelId = c.Int(nullable: false),
                        Map = c.String(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.GameMapId)
                .ForeignKey("dbo.LevelKoban", t => t.LevelId, cascadeDelete: true)
                .Index(t => t.LevelId);
            
            CreateTable(
                "dbo.GameLevelMovement",
                c => new
                    {
                        GameLevelMovementId = c.Int(nullable: false, identity: true),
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
            
            CreateTable(
                "dbo.UserKoban",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.UserId);
            
            CreateTable(
                "dbo.RecordKoban",
                c => new
                    {
                        RecordId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        NameGamer = c.String(nullable: false),
                        Point = c.Int(nullable: false),
                        time = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.RecordId)
                .ForeignKey("dbo.UserKoban", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.LevelKoban",
                c => new
                    {
                        LevelId = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.LevelId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.GameMapKoban", "LevelId", "dbo.LevelKoban");
            DropForeignKey("dbo.RecordKoban", "UserId", "dbo.UserKoban");
            DropForeignKey("dbo.GameLevelMovement", "UserId", "dbo.UserKoban");
            DropForeignKey("dbo.GameLevelComplete", "UserId", "dbo.UserKoban");
            DropForeignKey("dbo.GameLevelMovement", "GameMapId", "dbo.GameMapKoban");
            DropForeignKey("dbo.GameLevelComplete", "GameMapId", "dbo.GameMapKoban");
            DropIndex("dbo.RecordKoban", new[] { "UserId" });
            DropIndex("dbo.GameLevelMovement", new[] { "UserId" });
            DropIndex("dbo.GameLevelMovement", new[] { "GameMapId" });
            DropIndex("dbo.GameMapKoban", new[] { "LevelId" });
            DropIndex("dbo.GameLevelComplete", new[] { "GameMapId" });
            DropIndex("dbo.GameLevelComplete", new[] { "UserId" });
            DropTable("dbo.LevelKoban");
            DropTable("dbo.RecordKoban");
            DropTable("dbo.UserKoban");
            DropTable("dbo.GameLevelMovement");
            DropTable("dbo.GameMapKoban");
            DropTable("dbo.GameLevelComplete");
            DropTable("dbo.ErrorMessage");
            DropTable("dbo.ConfigKoban");
        }
    }
}
