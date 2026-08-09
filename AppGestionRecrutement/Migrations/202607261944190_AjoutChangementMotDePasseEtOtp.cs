namespace AppGestionRecrutement.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AjoutChangementMotDePasseEtOtp : DbMigration
    {
        public override void Up()
        {
            AddColumn("Personnes", "DoitChangerMotDePasse", c => c.Boolean(nullable: false, defaultValue: true));
            AddColumn("Personnes", "OtpCode", c => c.String(maxLength: 10, unicode: false));
            AddColumn("Personnes", "OtpExpiration", c => c.DateTime(nullable: true));
        }
        
        public override void Down()
        {
            DropColumn("Personnes", "OtpExpiration");
            DropColumn("Personnes", "OtpCode");
            DropColumn("Personnes", "DoitChangerMotDePasse");
        }
    }
}
