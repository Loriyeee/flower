namespace FLOWER.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddWorks : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Works",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        Category = c.String(maxLength: 50),
                        Content = c.String(nullable: false, maxLength: 4000),
                        Rating = c.Int(nullable: false),
                        ImagePath = c.String(maxLength: 4000),
                        CreateTime = c.DateTime(nullable: false),
                        Author = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Works");
        }
    }
}
