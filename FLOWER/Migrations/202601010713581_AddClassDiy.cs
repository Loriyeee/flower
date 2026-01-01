namespace FLOWER.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddClassDiy : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Classdiys",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StoreID = c.Int(nullable: false),
                        ClassName = c.String(nullable: false, maxLength: 4000),
                        PointCost = c.Int(nullable: false),
                        ClassDate = c.DateTime(nullable: false),
                        LimitNum = c.Int(nullable: false),
                        Description = c.String(maxLength: 4000),
                        Status = c.String(maxLength: 4000),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Classdiys");
        }
    }
}
