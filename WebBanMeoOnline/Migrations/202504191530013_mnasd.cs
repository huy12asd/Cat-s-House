namespace WebBanMeoOnline.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mnasd : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "Date", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AspNetUsers", "Date", c => c.String());
        }
    }
}
