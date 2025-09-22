namespace WebBanMeoOnline.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hda : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "Address", c => c.String());
            AddColumn("dbo.AspNetUsers", "Date", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "Date");
            DropColumn("dbo.AspNetUsers", "Address");
        }
    }
}
