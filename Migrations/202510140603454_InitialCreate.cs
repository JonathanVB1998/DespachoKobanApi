namespace Reservacion.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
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
                "dbo.LevelKoban",
                c => new
                    {
                        LevelId = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.LevelId);
            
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
                "dbo.UserKoban",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.RecordKoban", "UserId", "dbo.UserKoban");
            DropForeignKey("dbo.GameMapKoban", "LevelId", "dbo.LevelKoban");
            DropIndex("dbo.RecordKoban", new[] { "UserId" });
            DropIndex("dbo.GameMapKoban", new[] { "LevelId" });
            DropTable("dbo.UserKoban");
            DropTable("dbo.RecordKoban");
            DropTable("dbo.LevelKoban");
            DropTable("dbo.GameMapKoban");
            DropTable("dbo.ErrorMessage");
            DropTable("dbo.ConfigKoban");
        }
    }
}
