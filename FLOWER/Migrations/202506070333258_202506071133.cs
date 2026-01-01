namespace FLOWER.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _202506071133 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CartOrderItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CartOrderId = c.Int(nullable: false),
                        ProductId = c.Int(nullable: false),
                        ProductName = c.String(maxLength: 100),
                        ProductSpec = c.String(maxLength: 100),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Quantity = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CartOrders", t => t.CartOrderId, cascadeDelete: true)
                .Index(t => t.CartOrderId);
            
            CreateTable(
                "dbo.CartOrders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MemberId = c.Int(nullable: false),
                        OrderDate = c.DateTime(nullable: false),
                        UsedPoints = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Remark = c.String(maxLength: 300),
                        OrderStatus = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Members", t => t.MemberId, cascadeDelete: true)
                .Index(t => t.MemberId);
            
            CreateTable(
                "dbo.Members",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Account = c.String(nullable: false, maxLength: 50),
                        Password = c.String(nullable: false, maxLength: 50),
                        Name = c.String(maxLength: 100),
                        Email = c.String(maxLength: 100),
                        Address = c.String(maxLength: 200),
                        LineID = c.String(maxLength: 50),
                        Points = c.Int(nullable: false),
                        PointsExpiryDate = c.DateTime(),
                        Role = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CheckInEvents",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 4000),
                        Description = c.String(maxLength: 4000),
                        Code = c.String(nullable: false, maxLength: 4000),
                        StartDate = c.DateTime(),
                        EndDate = c.DateTime(),
                        IsClosed = c.Boolean(nullable: false),
                        IsCurrent = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CheckInRecords",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MemberId = c.Int(nullable: false),
                        EventId = c.Int(nullable: false),
                        CheckInTime = c.DateTime(nullable: false),
                        CheckInEvent_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CheckInEvents", t => t.CheckInEvent_Id)
                .Index(t => t.CheckInEvent_Id);
            
            CreateTable(
                "dbo.CheckInWinners",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MemberId = c.Int(nullable: false),
                        EventId = c.Int(nullable: false),
                        Prize = c.String(maxLength: 4000),
                        Point = c.Int(),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Comments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 4000),
                        Email = c.String(maxLength: 4000),
                        Category = c.String(nullable: false, maxLength: 4000),
                        Content = c.String(nullable: false, maxLength: 4000),
                        Rating = c.Int(nullable: false),
                        ImagePath = c.String(maxLength: 4000),
                        Reply = c.String(maxLength: 4000),
                        ReplyTime = c.DateTime(),
                        CreateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.HomeShows",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(maxLength: 4000),
                        Description = c.String(maxLength: 4000),
                        ImagePath = c.String(maxLength: 4000),
                        LinkUrl = c.String(maxLength: 4000),
                        Category = c.String(maxLength: 4000),
                        SortOrder = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Markets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        Content = c.String(nullable: false, maxLength: 4000),
                        Place = c.String(maxLength: 4000),
                        ImagePath = c.String(maxLength: 4000),
                        Date = c.String(maxLength: 4000),
                        IsActive = c.Boolean(nullable: false),
                        Mark = c.String(maxLength: 4000),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ORDERs",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NAME = c.String(maxLength: 4000),
                        TEL = c.String(maxLength: 4000),
                        LINE = c.String(maxLength: 4000),
                        MAIL = c.String(maxLength: 4000),
                        DEMAND_DATE = c.DateTime(),
                        TIME = c.String(maxLength: 4000),
                        ITEM1 = c.String(maxLength: 4000),
                        ITEM2 = c.String(maxLength: 4000),
                        ITEM3 = c.String(maxLength: 4000),
                        ITEM4 = c.String(maxLength: 4000),
                        ITEM5 = c.String(maxLength: 4000),
                        KIND = c.String(maxLength: 4000),
                        QTY = c.Int(nullable: false),
                        PRICE = c.Int(nullable: false),
                        MEMO = c.String(maxLength: 4000),
                        CUSTOM_ITEMS = c.String(maxLength: 4000),
                        CloseCode = c.String(maxLength: 4000),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.STOREs",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NAME = c.String(maxLength: 30),
                        SNAME = c.String(maxLength: 30),
                        PICNAME = c.String(maxLength: 100),
                        PRICE = c.Int(nullable: false),
                        MARK = c.String(maxLength: 100),
                        MARK2 = c.String(maxLength: 100),
                        MARK3 = c.String(maxLength: 100),
                        QTY = c.Int(nullable: false),
                        COST = c.Int(nullable: false),
                        IsAvailable = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CheckInRecords", "CheckInEvent_Id", "dbo.CheckInEvents");
            DropForeignKey("dbo.CartOrders", "MemberId", "dbo.Members");
            DropForeignKey("dbo.CartOrderItems", "CartOrderId", "dbo.CartOrders");
            DropIndex("dbo.CheckInRecords", new[] { "CheckInEvent_Id" });
            DropIndex("dbo.CartOrders", new[] { "MemberId" });
            DropIndex("dbo.CartOrderItems", new[] { "CartOrderId" });
            DropTable("dbo.STOREs");
            DropTable("dbo.ORDERs");
            DropTable("dbo.Markets");
            DropTable("dbo.HomeShows");
            DropTable("dbo.Comments");
            DropTable("dbo.CheckInWinners");
            DropTable("dbo.CheckInRecords");
            DropTable("dbo.CheckInEvents");
            DropTable("dbo.Members");
            DropTable("dbo.CartOrders");
            DropTable("dbo.CartOrderItems");
        }
    }
}
