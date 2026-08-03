namespace AppGestionRecrutement.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AjoutChangementMotDePasseEtOtp : DbMigration
    {
        public override void Up()
        {
        }
        
        public override void Down()
        {
            DropColumn("dbo.Personnes", "OtpExpiration");
            DropColumn("dbo.Personnes", "OtpCode");
            DropColumn("dbo.Personnes", "DoitChangerMotDePasse");
        }
    }
}
